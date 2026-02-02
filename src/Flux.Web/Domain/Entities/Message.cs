using Flux.Web.Domain.Common;

namespace Flux.Web.Domain.Entities;

public class Message : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public Guid SenderId { get; set; }
    public ApplicationUser Sender { get; set; } = null!;
    
    public Guid ChannelId { get; set; }
    public Channel Channel { get; set; } = null!;
    
    public Guid? ParentMessageId { get; set; }
    public Message? ParentMessage { get; set; }
    public ICollection<Message> Replies { get; set; } = new List<Message>();
    
    // For Message-to-Task
    public Guid? AssociatedTaskId { get; set; }
}
