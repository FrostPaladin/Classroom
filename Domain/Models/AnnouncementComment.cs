using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class AnnouncementComment
{
    public int Id { get; set; }

    public int AnnouncementId { get; set; }

    public int UserId { get; set; }

    public string CommentText { get; set; } = null!;

    public int? ParentCommentId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Announcement Announcement { get; set; } = null!;

    public virtual ICollection<AnnouncementComment> InverseParentComment { get; set; } = new List<AnnouncementComment>();

    public virtual AnnouncementComment? ParentComment { get; set; }

    public virtual User User { get; set; } = null!;
}
