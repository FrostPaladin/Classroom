namespace Classroom.Contracts.Grade
{
    public class CreateGradeRequest
    {
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public decimal? PointsEarned { get; set; }
        public decimal? MaxPoints { get; set; }
        public string? Feedback { get; set; }
        public int GradedById { get; set; }
    }

    public class UpdateGradeRequest
    {
        public decimal? PointsEarned { get; set; }
        public decimal? MaxPoints { get; set; }
        public string? Feedback { get; set; }
    }

    public class GradeResponse
    {
        public int Id { get; set; }
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public int StudentId { get; set; }
        public decimal? PointsEarned { get; set; }
        public decimal? MaxPoints { get; set; }
        public string? Feedback { get; set; }
        public int? GradedById { get; set; }
        public DateTime? GradedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string AssignmentTitle { get; set; } = string.Empty;
        public string GraderName { get; set; } = string.Empty;
        public decimal? Percentage => MaxPoints > 0 && PointsEarned.HasValue
            ? (PointsEarned.Value / MaxPoints.Value) * 100
            : null;
        public string? LetterGrade { get; set; }
    }

    public class GradeStatisticsResponse
    {
        public decimal AverageGrade { get; set; }
        public decimal HighestGrade { get; set; }
        public decimal LowestGrade { get; set; }
        public int TotalGraded { get; set; }
        public int TotalUngraded { get; set; }
        public Dictionary<string, int> GradeDistribution { get; set; } = new Dictionary<string, int>();
    }
}