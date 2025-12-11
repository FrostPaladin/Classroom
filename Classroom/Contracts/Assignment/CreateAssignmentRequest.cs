namespace Classroom.Contracts.Assignment
{
    public class CreateAssignmentRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Instructions { get; set; }
        public int CourseId { get; set; }
        public int CreatedById { get; set; }
        public decimal? MaxPoints { get; set; }
        public DateTime? DueDate { get; set; }
        public string AssignmentType { get; set; } = "assignment";
        public string Status { get; set; } = "draft";
    }

    public class UpdateAssignmentRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Instructions { get; set; }
        public decimal? MaxPoints { get; set; }
        public DateTime? DueDate { get; set; }
        public string AssignmentType { get; set; } = "assignment";
        public string Status { get; set; } = "draft";
    }

    public class SubmitAssignmentRequest
    {
        public string? SubmissionText { get; set; }
        public string? SubmissionFileUrl { get; set; }
        public string? SubmissionFileName { get; set; }
    }
}