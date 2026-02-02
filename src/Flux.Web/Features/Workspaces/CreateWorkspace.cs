using Flux.Web.Common.Results;
using Flux.Web.Domain.Entities;
using Flux.Web.Infrastructure.Persistence;
using FluentValidation;
using MediatR;

namespace Flux.Web.Features.Workspaces;

public class CreateWorkspaceCommand : IRequest<Result<Guid>>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }
}

public class CreateWorkspaceValidator : AbstractValidator<CreateWorkspaceCommand>
{
    public CreateWorkspaceValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500);
    }
}

public class CreateWorkspaceHandler : IRequestHandler<CreateWorkspaceCommand, Result<Guid>>
{
    private readonly AppDbContext _context;

    public CreateWorkspaceHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateWorkspaceCommand request, CancellationToken cancellationToken)
    {
        var workspace = new Workspace
        {
            Name = request.Name,
            Description = request.Description,
            OwnerId = request.OwnerId,
            InviteCode = Guid.NewGuid().ToString("N")[..8].ToUpper() // Generate 8-char random code
        };

        // Add default general channel
        workspace.Channels.Add(new Channel
        {
            Name = "general",
            Description = "General discussion",
            IsPrivate = false
        });

        _context.Workspaces.Add(workspace);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(workspace.Id);
    }
}
