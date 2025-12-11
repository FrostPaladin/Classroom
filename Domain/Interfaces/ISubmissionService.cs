using Domain.Models;

namespace Domain.Interfaces
{
    public interface ISubmissionService
    {
        Task<List<Submission>> GetAll();
        Task<Submission> GetById(int id);
        Task<List<Submission>> GetByAssignment(int assignmentId);
        Task<List<Submission>> GetByStudent(int studentId);
        Task<Grade> GradeSubmission(int submissionId, Grade grade);
        Task<Grade?> GetGrade(int submissionId);
    }
}