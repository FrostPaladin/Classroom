using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;
using Domain.Models;
using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public class CourseRepository : RepositoryBase<Course>, ICourseRepository
    {
        public CourseRepository(ClasroomContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<Course?> GetByClassCode(string classCode)
        {
            var courses = await FindByCondition(c => c.ClassCode == classCode);
            return courses.FirstOrDefault();
        }

        public async Task<List<Course>> GetCoursesByUser(int userId)
        {
            var courseIds = await RepositoryContext.CourseEnrollments
                .Where(ce => ce.UserId == userId)
                .Select(ce => ce.CourseId)
                .ToListAsync();

            return await FindByCondition(c => courseIds.Contains(c.Id));
        }

        public async Task<List<Course>> GetCoursesByTeacher(int teacherId)
        {
            return await FindByCondition(c => c.CreatedBy == teacherId);
        }

        public async Task<List<User>> GetCourseStudents(int courseId)
        {
            var studentIds = await RepositoryContext.CourseEnrollments
                .Where(ce => ce.CourseId == courseId && ce.EnrollmentRole == "student")
                .Select(ce => ce.UserId)
                .ToListAsync();

            return await RepositoryContext.Users
                .Where(u => studentIds.Contains(u.Id))
                .ToListAsync();
        }

        public async Task<List<User>> GetCourseTeachers(int courseId)
        {
            var teacherIds = await RepositoryContext.CourseEnrollments
                .Where(ce => ce.CourseId == courseId && ce.EnrollmentRole == "teacher")
                .Select(ce => ce.UserId)
                .ToListAsync();

            return await RepositoryContext.Users
                .Where(u => teacherIds.Contains(u.Id))
                .ToListAsync();
        }
    }
}