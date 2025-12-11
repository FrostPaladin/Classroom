using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Interfaces
{
    public interface IAssignmentRepository : IRepositoryBase<Assignment>
    {
        Task<List<Assignment>> GetAssignmentsByCourse(int courseId);
        Task<List<Assignment>> GetAssignmentsByTeacher(int teacherId);
        Task<List<Assignment>> GetAssignmentsForStudent(int studentId);
    }
}
