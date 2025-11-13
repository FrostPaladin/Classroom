using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class Submission
{
    public int Id { get; set; }

    public int AssignmentId { get; set; }

    public int StudentId { get; set; }

    public string? SubmissionText { get; set; }

    public string? SubmissionFileUrl { get; set; }

    public string? SubmissionFileName { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public bool? LateSubmission { get; set; }

    public string? Status { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual Grade? Grade { get; set; }

    public virtual User Student { get; set; } = null!;
}
