namespace Base.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
    //Relacionamento N-para-N | Versão mais simples de relacionento (junção implícita), não permite adicionar mais dados à relação
    // public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    
    public virtual ICollection<ProjectUser> ProjectUsers { get; set; } = new List<ProjectUser>();
}
