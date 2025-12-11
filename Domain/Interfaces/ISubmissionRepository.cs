using Domain.Models;
namespace Domain.Interfaces
{
    public interface ISubmissionRepository : IRepositoryBase<Submission>
    {
        Task<List<Submission>> GetSubmissionsByAssignment(int assignmentId);
        Task<Submission?> GetStudentSubmission(int assignmentId, int studentId);
        Task<List<Submission>> GetSubmissionsByStudent(int studentId);
    }
}