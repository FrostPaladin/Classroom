using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;
using Domain.Models;
using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public class GradeRepository : RepositoryBase<Grade>, IGradeRepository
    {
        public GradeRepository(ClasroomContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<Grade?> GetBySubmissionId(int submissionId)
        {
            var grades = await FindByCondition(g => g.SubmissionId == submissionId);
            return grades.FirstOrDefault();
        }

        public async Task<List<Grade>> GetGradesByAssignment(int assignmentId)
        {
            return await FindByCondition(g => g.AssignmentId == assignmentId);
        }

        public async Task<List<Grade>> GetGradesByStudent(int studentId)
        {
            return await FindByCondition(g => g.StudentId == studentId);
        }

        public async Task<List<Grade>> GetGradesByCourse(int courseId)
        {
            var assignmentIds = await RepositoryContext.Assignments
                .Where(a => a.CourseId == courseId)
                .Select(a => a.Id)
                .ToListAsync();

            return await FindByCondition(g => assignmentIds.Contains(g.AssignmentId));
        }

        public async Task<decimal> GetStudentAverageGrade(int studentId)
        {
            var grades = await FindByCondition(g => g.StudentId == studentId && g.PointsEarned != null);
            return grades.Any() ? grades.Average(g => g.PointsEarned ?? 0) : 0;
        }

        public async Task<decimal> GetAssignmentAverageGrade(int assignmentId)
        {
            var grades = await FindByCondition(g => g.AssignmentId == assignmentId && g.PointsEarned != null);
            return grades.Any() ? grades.Average(g => g.PointsEarned ?? 0) : 0;
        }

        public async Task<bool> IsSubmissionGraded(int submissionId)
        {
            var grade = await GetBySubmissionId(submissionId);
            return grade != null;
        }
    }
}