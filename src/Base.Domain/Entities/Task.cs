using Base.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Base.Domain.Entities;

public class Task : BaseEntity
{
    public string Title { get; set; } =  string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public PriorityType Priority { get; set; }
    public StatusType Status { get; set; }

    //relacionamento 1-para-N com Project
    public Guid ProjectId { get; set; }
    public virtual Project Project { get; set; }

    // relacionamento opcional. Uma tarefa pode ser criada e ainda não ter um responsável atribuído
    public Guid? UserId { get; set; }
    public virtual User? User { get; set; }
    
    // Propriedade de Navegação para os Comentários
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
}
