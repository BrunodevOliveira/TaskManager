namespace Base.Domain.Entities;

public class Comment :BaseEntity
{
    public string Text { get; set; } = string.Empty;

    public Guid TaskId { get; set; }
    public virtual Task Task { get; set; }
    
    public Guid UserId { get; set; }
    public virtual User User { get; set; }
}