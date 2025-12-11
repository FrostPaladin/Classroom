using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Interfaces
{
    public interface IAssignmentService
    {
        Task<List<Assignment>> GetAll();
        Task<Assignment> GetById(int id);
        Task<List<Assignment>> GetAssignmentsByCourse(int courseId);
        Task<List<Assignment>> GetAssignmentsByTeacher(int teacherId);
        Task<List<Assignment>> GetAssignmentsForStudent(int studentId);
        Task<Assignment> Create(Assignment assignment);
        Task Update(Assignment assignment);
        Task Delete(int id);
        Task<List<Submission>> GetSubmissions(int assignmentId);
        Task<Submission> SubmitAssignment(int assignmentId, int studentId, Submission submission);
        Task<Grade> GradeSubmission(int submissionId, Grade grade);
    }
}
