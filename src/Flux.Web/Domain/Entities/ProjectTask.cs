using Flux.Web.Domain.Common;

namespace Flux.Web.Domain.Entities;

public class ProjectTask : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ProjectTaskStatus Status { get; set; } = ProjectTaskStatus.Todo;
    public ProjectTaskPriority Priority { get; set; } = ProjectTaskPriority.Medium;
    
    public DateTime? DueDate { get; set; }
    
    public Guid? AssigneeId { get; set; }
    public ApplicationUser? Assignee { get; set; }
    
    public Guid WorkspaceId { get; set; }
    public Workspace Workspace { get; set; } = null!;
    
    public Guid? OriginalMessageId { get; set; }
    public Message? OriginalMessage { get; set; }
}

public enum ProjectTaskStatus
{
    Todo,
    InProgress,
    Review,
    Done
}

public enum ProjectTaskPriority
{
    Low,
    Medium,
    High,
    Urgent
}
