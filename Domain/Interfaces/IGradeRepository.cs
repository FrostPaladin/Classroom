using Domain.Models;
namespace Domain.Interfaces
{
    public interface IGradeRepository : IRepositoryBase<Grade>
    {
        Task<Grade?> GetBySubmissionId(int submissionId);
        Task<List<Grade>> GetGradesByAssignment(int assignmentId);
        Task<List<Grade>> GetGradesByStudent(int studentId);
        Task<List<Grade>> GetGradesByCourse(int courseId);
        Task<decimal> GetStudentAverageGrade(int studentId);
        Task<decimal> GetAssignmentAverageGrade(int assignmentId);
        Task<bool> IsSubmissionGraded(int submissionId);
    }
}