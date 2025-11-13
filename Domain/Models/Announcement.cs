using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Announcement
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public bool? IsPinned { get; set; }

    public bool? AllowComments { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AnnouncementComment> AnnouncementComments { get; set; } = new List<AnnouncementComment>();

    public virtual Course Course { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;
}
