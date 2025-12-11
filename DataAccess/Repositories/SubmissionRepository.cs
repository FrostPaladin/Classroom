using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;
using Domain.Models;
using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public class SubmissionRepository : RepositoryBase<Submission>, ISubmissionRepository
    {
        public SubmissionRepository(ClasroomContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<List<Submission>> GetSubmissionsByAssignment(int assignmentId)
        {
            return await FindByCondition(s => s.AssignmentId == assignmentId);
        }

        public async Task<Submission?> GetStudentSubmission(int assignmentId, int studentId)
        {
            var submissions = await FindByCondition(s =>
                s.AssignmentId == assignmentId && s.StudentId == studentId);
            return submissions.FirstOrDefault();
        }

        public async Task<List<Submission>> GetSubmissionsByStudent(int studentId)
        {
            return await FindByCondition(s => s.StudentId == studentId);
        }
    }
}