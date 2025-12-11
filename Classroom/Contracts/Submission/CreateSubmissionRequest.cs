namespace Classroom.Contracts.Submission
{
    public class GradeSubmissionRequest
    {
        public decimal? PointsEarned { get; set; }
        public decimal? MaxPoints { get; set; }
        public string? Feedback { get; set; }
        public int GradedById { get; set; }
    }
}