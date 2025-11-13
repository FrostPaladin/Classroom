using System;
using System.Collections.Generic;

namespace Domain.Models;

public partial class CourseEnrollment
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int CourseId { get; set; }

    public string EnrollmentRole { get; set; } = null!;

    public DateTime? EnrollmentDate { get; set; }

    public bool? IsActive { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
