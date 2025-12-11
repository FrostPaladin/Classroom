using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interfaces;
using Domain.Models;

namespace Business_Logic.Services
{
    public class CourseService : ICourseService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;

        public CourseService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public async Task<List<Course>> GetAll()
        {
            return await _repositoryWrapper.Course.FindAll();
        }

        public async Task<Course> GetById(int id)
        {
            var courses = await _repositoryWrapper.Course.FindByCondition(x => x.Id == id);
            return courses.FirstOrDefault() ?? throw new Exception($"Course with id {id} not found");
        }

        public async Task<Course> GetByClassCode(string classCode)
        {
            var course = await _repositoryWrapper.Course.GetByClassCode(classCode);
            return course ?? throw new Exception($"Course with code {classCode} not found");
        }

        public async Task<List<Course>> GetCoursesByUser(int userId)
        {
            return await _repositoryWrapper.Course.GetCoursesByUser(userId);
        }

        public async Task<List<Course>> GetCoursesByTeacher(int teacherId)
        {
            return await _repositoryWrapper.Course.GetCoursesByTeacher(teacherId);
        }

        public async Task<Course> Create(Course course)
        {
            // Проверка на уникальность classCode
            var existing = await _repositoryWrapper.Course.GetByClassCode(course.ClassCode);
            if (existing != null)
                throw new Exception($"Course with code {course.ClassCode} already exists");

            await _repositoryWrapper.Course.Create(course);
            await _repositoryWrapper.Save();
            return course;
        }

        public async Task Update(Course course)
        {
            _repositoryWrapper.Course.Update(course);
            await _repositoryWrapper.Save();
        }

        public async Task Delete(int id)
        {
            var course = await GetById(id);
            await _repositoryWrapper.Course.Delete(course);
            await _repositoryWrapper.Save();
        }

        public async Task<Course> AddStudentToCourse(int courseId, int studentId)
        {
            var course = await GetById(courseId);

            // Проверяем, не записан ли уже студент
            var enrollment = await _repositoryWrapper.CourseEnrollment
                .FindByCondition(x => x.CourseId == courseId && x.UserId == studentId);

            if (enrollment.Any())
                throw new Exception("Student already enrolled in this course");

            var newEnrollment = new CourseEnrollment
            {
                CourseId = courseId,
                UserId = studentId,
                EnrollmentRole = "student",
                EnrollmentDate = DateTime.UtcNow
            };

            await _repositoryWrapper.CourseEnrollment.Create(newEnrollment);
            await _repositoryWrapper.Save();

            return course;
        }

        public async Task<Course> RemoveStudentFromCourse(int courseId, int studentId)
        {
            var enrollments = await _repositoryWrapper.CourseEnrollment
                .FindByCondition(x => x.CourseId == courseId && x.UserId == studentId);

            var enrollment = enrollments.FirstOrDefault();
            if (enrollment == null)
                throw new Exception("Student not found in this course");

            await _repositoryWrapper.CourseEnrollment.Delete(enrollment);
            await _repositoryWrapper.Save();

            return await GetById(courseId);
        }

        public async Task<List<User>> GetCourseStudents(int courseId)
        {
            return await _repositoryWrapper.Course.GetCourseStudents(courseId);
        }

        public async Task<List<User>> GetCourseTeachers(int courseId)
        {
            return await _repositoryWrapper.Course.GetCourseTeachers(courseId);
        }

        public async Task<int> GetCourseStudentCount(int courseId)
        {
            return await _repositoryWrapper.CourseEnrollment.GetStudentCount(courseId);
        }

        public async Task<bool> IsUserEnrolled(int courseId, int userId)
        {
            return await _repositoryWrapper.CourseEnrollment.IsUserEnrolled(courseId, userId);
        }
    }
}
