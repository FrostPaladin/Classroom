namespace Domain.Models
{
    public class GradeStatistics
    {
        public decimal AverageGrade { get; set; }
        public decimal HighestGrade { get; set; }
        public decimal LowestGrade { get; set; }
        public int TotalGraded { get; set; }
        public int TotalUngraded { get; set; }
        public Dictionary<string, int> GradeDistribution { get; set; } = new Dictionary<string, int>();
    }
}