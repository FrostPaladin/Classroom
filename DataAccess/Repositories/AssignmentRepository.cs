using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;
using Domain.Models;
using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public class AssignmentRepository : RepositoryBase<Assignment>, IAssignmentRepository
    {
        public AssignmentRepository(ClasroomContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<List<Assignment>> GetAssignmentsByCourse(int courseId)
        {
            return await FindByCondition(a => a.CourseId == courseId);
        }

        public async Task<List<Assignment>> GetAssignmentsByTeacher(int teacherId)
        {
            return await FindByCondition(a => a.CreatedBy == teacherId);
        }

        public async Task<List<Assignment>> GetAssignmentsForStudent(int studentId)
        {
            // Получаем курсы, в которых состоит студент
            var courseIds = await Context.Set<CourseEnrollment>()
                .Where(ce => ce.UserId == studentId && ce.EnrollmentRole == "student")
                .Select(ce => ce.CourseId)
                .ToListAsync();

            // Получаем задания из этих курсов
            return await FindByCondition(a => courseIds.Contains(a.CourseId));
        }

        private ClasroomContext Context => RepositoryContext;
    }
}