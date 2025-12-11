using Domain.Models;
using System.Linq.Expressions;

namespace Domain.Interfaces
{
    public interface ICourseEnrollmentRepository : IRepositoryBase<CourseEnrollment>
    {
        Task<CourseEnrollment?> GetEnrollment(int courseId, int userId);
        Task<List<CourseEnrollment>> GetEnrollmentsByCourse(int courseId);
        Task<List<CourseEnrollment>> GetEnrollmentsByUser(int userId);
        Task<List<CourseEnrollment>> GetEnrollmentsByRole(int courseId, string role);
        Task<int> GetStudentCount(int courseId);
        Task<int> GetTeacherCount(int courseId);
        Task<bool> IsUserEnrolled(int courseId, int userId);
        Task<bool> IsUserEnrolledAsTeacher(int courseId, int userId);
        Task<bool> IsUserEnrolledAsStudent(int courseId, int userId);
    }
}