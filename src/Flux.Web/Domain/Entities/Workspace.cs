using Flux.Web.Domain.Common;

namespace Flux.Web.Domain.Entities;

public class Workspace : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string InviteCode { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }
    
    public ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
    public ICollection<Channel> Channels { get; set; } = new List<Channel>();
}
