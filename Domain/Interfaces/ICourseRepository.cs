using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Interfaces
{
    public interface ICourseRepository : IRepositoryBase<Course>
    {
        Task<Course?> GetByClassCode(string classCode);
        Task<List<Course>> GetCoursesByUser(int userId);
        Task<List<Course>> GetCoursesByTeacher(int teacherId);
        Task<List<User>> GetCourseStudents(int courseId);
        Task<List<User>> GetCourseTeachers(int courseId);
    }
}
