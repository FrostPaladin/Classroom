using Domain.Models;

namespace Domain.Interfaces
{
    public interface IEnrollmentService
    {
        Task<List<CourseEnrollment>> GetAll();
        Task<CourseEnrollment> GetById(int id);
        Task<CourseEnrollment> Create(CourseEnrollment enrollment);
        Task Update(CourseEnrollment enrollment);
        Task Delete(int id);
        Task<List<CourseEnrollment>> GetByCourse(int courseId);
        Task<List<CourseEnrollment>> GetByUser(int userId);
        Task<List<CourseEnrollment>> GetByRole(int courseId, string role);
        Task RemoveFromCourse(int courseId, int userId);
        Task<int> GetStudentCount(int courseId);
        Task<int> GetTeacherCount(int courseId);
        Task<bool> IsUserEnrolled(int courseId, int userId);
        Task<bool> IsUserTeacher(int courseId, int userId);
        Task<bool> IsUserStudent(int courseId, int userId);
        Task<BulkEnrollmentResult> BulkEnroll(int courseId, List<int> userIds, string role);
    }

    public class BulkEnrollmentResult
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<int> FailedUserIds { get; set; } = new List<int>();
    }
}