using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;

namespace Domain.Interfaces
{
    public interface ICourseService
    {
        Task<List<Course>> GetAll();
        Task<Course> GetById(int id);
        Task<Course> GetByClassCode(string classCode);
        Task<List<Course>> GetCoursesByUser(int userId);
        Task<List<Course>> GetCoursesByTeacher(int teacherId);
        Task<Course> Create(Course course);
        Task Update(Course course);
        Task Delete(int id);
        Task<Course> AddStudentToCourse(int courseId, int studentId);
        Task<Course> RemoveStudentFromCourse(int courseId, int studentId);
        Task<List<User>> GetCourseStudents(int courseId);
        Task<List<User>> GetCourseTeachers(int courseId);
    }
}
