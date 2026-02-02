using Flux.Web.Common.Results;
using Flux.Web.Domain.Entities;
using Flux.Web.Infrastructure.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Flux.Web.Features.Workspaces;

public record JoinWorkspaceCommand(string InviteCode, Guid UserId) : IRequest<Result<Guid>>;

public class JoinWorkspaceValidator : AbstractValidator<JoinWorkspaceCommand>
{
    public JoinWorkspaceValidator()
    {
        RuleFor(x => x.InviteCode).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}

public class JoinWorkspaceHandler : IRequestHandler<JoinWorkspaceCommand, Result<Guid>>
{
    private readonly AppDbContext _context;

    public JoinWorkspaceHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(JoinWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var workspace = await _context.Workspaces
            .Include(w => w.Members)
            .FirstOrDefaultAsync(w => w.InviteCode == request.InviteCode, cancellationToken);

        if (workspace == null)
            return Result<Guid>.Failure("Invalid invite code or workspace not found.");

        if (workspace.Members.Any(m => m.Id == request.UserId))
            return Result<Guid>.Success(workspace.Id); // Already a member, just return ID

        var user = await _context.Users.FindAsync(new object[] { request.UserId }, cancellationToken);
        if (user == null)
            return Result<Guid>.Failure("User not found.");

        workspace.Members.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(workspace.Id);
    }
}
