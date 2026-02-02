using Flux.Web.Domain.Common;

namespace Flux.Web.Domain.Entities;

public class Channel : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsPrivate { get; set; }
    public Guid WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;
    
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
