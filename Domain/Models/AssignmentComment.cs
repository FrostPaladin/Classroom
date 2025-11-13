using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class AssignmentComment
{
    public int Id { get; set; }

    public int AssignmentId { get; set; }

    public int UserId { get; set; }

    public string CommentText { get; set; } = null!;

    public bool? IsPrivate { get; set; }

    public int? ParentCommentId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual ICollection<AssignmentComment> InverseParentComment { get; set; } = new List<AssignmentComment>();

    public virtual AssignmentComment? ParentComment { get; set; }

    public virtual User User { get; set; } = null!;
}
