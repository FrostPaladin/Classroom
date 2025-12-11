using Domain.Models;

namespace Domain.Interfaces
{
    public interface IGradeService
    {
        Task<List<Grade>> GetAll();
        Task<Grade> GetById(int id);
        Task<Grade> Create(Grade grade);
        Task Update(Grade grade);
        Task Delete(int id);
        Task<List<Grade>> GetByStudent(int studentId);
        Task<List<Grade>> GetByAssignment(int assignmentId);
        Task<List<Grade>> GetByCourse(int courseId);
        Task<decimal> GetStudentAverage(int studentId);
        Task<GradeStatistics> GetAssignmentStatistics(int assignmentId);
    }
}