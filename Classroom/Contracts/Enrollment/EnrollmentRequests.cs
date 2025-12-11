namespace Classroom.Contracts.Enrollment
{
    public class CreateEnrollmentRequest
    {
        public int CourseId { get; set; }
        public int UserId { get; set; }
        public string EnrollmentRole { get; set; } = "student"; // "student" or "teacher"
    }

    public class UpdateEnrollmentRequest
    {
        public string EnrollmentRole { get; set; } = "student";
        public bool IsActive { get; set; } = true;
    }

    public class BulkEnrollmentRequest
    {
        public List<int> UserIds { get; set; } = new List<int>();
        public string Role { get; set; } = "student";
    }

    public class EnrollmentResponse
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int UserId { get; set; }
        public string EnrollmentRole { get; set; } = string.Empty;
        public DateTime EnrollmentDate { get; set; }
        public bool IsActive { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public string CourseTitle { get; set; } = string.Empty;
        public string CourseCode { get; set; } = string.Empty;
    }

    public class BulkEnrollmentResult
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<int> FailedUserIds { get; set; } = new List<int>();
    }
}