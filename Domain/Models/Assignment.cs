using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Assignment
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Instructions { get; set; }

    public decimal? MaxPoints { get; set; }

    public DateTime? DueDate { get; set; }

    public string? Topic { get; set; }

    public string? AssignmentType { get; set; }

    public string? Status { get; set; }

    public bool? AllowLateSubmissions { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<AssignmentComment> AssignmentComments { get; set; } = new List<AssignmentComment>();

    public virtual Course Course { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public virtual ICollection<Submission> Submissions { get; set; } = new List<Submission>();
}
