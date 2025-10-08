namespace Base.Domain.Entities;

public class Project : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    // Versão mais simples de relacionento (junção implícita), não permite adicionar mais dados à relação
    // public virtual ICollection<User> Users { get; set; } = new List<User>();
    public virtual ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>(); 
 
    public virtual ICollection<Task> Tasks { get; set; } = new List<Task>();
    
}