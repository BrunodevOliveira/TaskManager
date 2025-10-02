namespace Base.Domain.Entities;

public class ProjectUser : BaseEntity
{
    public Guid ProjectId { get; set; } 
    public Project Project { get; set; }
    
    public Guid UserId { get; set; }
    public User User { get; set; }
}