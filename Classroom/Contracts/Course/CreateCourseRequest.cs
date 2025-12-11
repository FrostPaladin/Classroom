namespace Classroom.Contracts.Course
{
    public class CreateCourseRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Subject { get; set; }
        public string? Section { get; set; }
        public string? Room { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string ThemeColor { get; set; } = "#1a73e8";
        public int CreatedBy { get; set; }
    }

    public class UpdateCourseRequest
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Subject { get; set; }
        public string? Section { get; set; }
        public string? Room { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string ThemeColor { get; set; } = "#1a73e8";
        public bool IsArchived { get; set; } = false;
    }
}