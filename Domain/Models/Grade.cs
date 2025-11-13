using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Grade
{
    public int Id { get; set; }

    public int SubmissionId { get; set; }

    public int AssignmentId { get; set; }

    public int StudentId { get; set; }

    public decimal? PointsEarned { get; set; }

    public decimal? MaxPoints { get; set; }

    public string? Feedback { get; set; }

    public int? GradedBy { get; set; }

    public DateTime? GradedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual User? GradedByNavigation { get; set; }

    public virtual User Student { get; set; } = null!;

    public virtual Submission Submission { get; set; } = null!;
}
