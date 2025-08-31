namespace Base.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public virtual ICollection<User> Users { get; set; } = new List<User>();
    
    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
}