using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class CourseMaterial
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? FileUrl { get; set; }

    public string? FileName { get; set; }

    public long? FileSize { get; set; }

    public string? FileType { get; set; }

    public string? Topic { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;
}
