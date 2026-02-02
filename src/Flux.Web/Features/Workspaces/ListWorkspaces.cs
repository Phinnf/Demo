using Flux.Web.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Flux.Web.Features.Workspaces;

public record ListWorkspacesQuery() : IRequest<List<WorkspaceDto>>;

public record WorkspaceDto(Guid Id, string Name, string Description, int MemberCount);

public class ListWorkspacesHandler : IRequestHandler<ListWorkspacesQuery, List<WorkspaceDto>>
{
    private readonly AppDbContext _context;

    public ListWorkspacesHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<WorkspaceDto>> Handle(ListWorkspacesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Workspaces
            .Select(w => new WorkspaceDto(w.Id, w.Name, w.Description, w.Members.Count))
            .ToListAsync(cancellationToken);
    }
}
