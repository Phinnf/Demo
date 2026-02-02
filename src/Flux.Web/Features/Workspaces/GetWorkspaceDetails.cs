using Flux.Web.Domain.Entities;
using Flux.Web.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Flux.Web.Features.Workspaces;

public record GetWorkspaceDetailsQuery(Guid WorkspaceId) : IRequest<WorkspaceDetailsDto?>;

public record WorkspaceDetailsDto(Guid Id, string Name, string InviteCode, List<ChannelDto> Channels);
public record ChannelDto(Guid Id, string Name, string? Description, bool IsPrivate);

public class GetWorkspaceDetailsHandler : IRequestHandler<GetWorkspaceDetailsQuery, WorkspaceDetailsDto?>
{
    private readonly AppDbContext _context;

    public GetWorkspaceDetailsHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<WorkspaceDetailsDto?> Handle(GetWorkspaceDetailsQuery request, CancellationToken cancellationToken)
    {
        var workspace = await _context.Workspaces
            .Include(w => w.Channels)
            .FirstOrDefaultAsync(w => w.Id == request.WorkspaceId, cancellationToken);

        if (workspace == null) return null;

        return new WorkspaceDetailsDto(
            workspace.Id,
            workspace.Name,
            workspace.InviteCode,
            workspace.Channels.Select(c => new ChannelDto(c.Id, c.Name, c.Description, c.IsPrivate)).ToList()
        );
    }
}
