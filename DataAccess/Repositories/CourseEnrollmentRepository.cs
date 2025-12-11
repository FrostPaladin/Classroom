using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;
using Domain.Models;
using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public class CourseEnrollmentRepository : RepositoryBase<CourseEnrollment>, ICourseEnrollmentRepository
    {
        public CourseEnrollmentRepository(ClasroomContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<CourseEnrollment?> GetEnrollment(int courseId, int userId)
        {
            var enrollments = await FindByCondition(ce =>
                ce.CourseId == courseId && ce.UserId == userId);
            return enrollments.FirstOrDefault();
        }

        public async Task<List<CourseEnrollment>> GetEnrollmentsByCourse(int courseId)
        {
            return await FindByCondition(ce => ce.CourseId == courseId);
        }

        public async Task<List<CourseEnrollment>> GetEnrollmentsByUser(int userId)
        {
            return await FindByCondition(ce => ce.UserId == userId);
        }

        public async Task<List<CourseEnrollment>> GetEnrollmentsByRole(int courseId, string role)
        {
            return await FindByCondition(ce =>
                ce.CourseId == courseId && ce.EnrollmentRole == role);
        }

        public async Task<int> GetStudentCount(int courseId)
        {
            return await RepositoryContext.CourseEnrollments
                .CountAsync(ce => ce.CourseId == courseId && ce.EnrollmentRole == "student");
        }

        public async Task<int> GetTeacherCount(int courseId)
        {
            return await RepositoryContext.CourseEnrollments
                .CountAsync(ce => ce.CourseId == courseId && ce.EnrollmentRole == "teacher");
        }

        public async Task<bool> IsUserEnrolled(int courseId, int userId)
        {
            return await RepositoryContext.CourseEnrollments
                .AnyAsync(ce => ce.CourseId == courseId && ce.UserId == userId);
        }

        public async Task<bool> IsUserEnrolledAsTeacher(int courseId, int userId)
        {
            return await RepositoryContext.CourseEnrollments
                .AnyAsync(ce => ce.CourseId == courseId &&
                               ce.UserId == userId &&
                               ce.EnrollmentRole == "teacher");
        }

        public async Task<bool> IsUserEnrolledAsStudent(int courseId, int userId)
        {
            return await RepositoryContext.CourseEnrollments
                .AnyAsync(ce => ce.CourseId == courseId &&
                               ce.UserId == userId &&
                               ce.EnrollmentRole == "student");
        }
    }
}