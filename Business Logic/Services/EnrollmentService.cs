using Domain.Interfaces;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Business_Logic.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IRepositoryWrapper _repositoryWrapper;

        public EnrollmentService(IRepositoryWrapper repositoryWrapper)
        {
            _repositoryWrapper = repositoryWrapper;
        }

        public async Task<List<CourseEnrollment>> GetAll()
        {
            return await _repositoryWrapper.CourseEnrollment.FindAll();
        }

        public async Task<CourseEnrollment> GetById(int id)
        {
            var enrollments = await _repositoryWrapper.CourseEnrollment.FindByCondition(x => x.Id == id);
            return enrollments.FirstOrDefault() ?? throw new Exception($"Enrollment with id {id} not found");
        }

        public async Task<CourseEnrollment> Create(CourseEnrollment enrollment)
        {
            // Проверяем существование курса
            var course = await _repositoryWrapper.Course
                .FindByCondition(c => c.Id == enrollment.CourseId);
            if (!course.Any())
                throw new Exception($"Course with id {enrollment.CourseId} not found");

            // Проверяем существование пользователя
            var user = await _repositoryWrapper.User
                .FindByCondition(u => u.Id == enrollment.UserId);
            if (!user.Any())
                throw new Exception($"User with id {enrollment.UserId} not found");

            // Проверяем, не записан ли уже пользователь
            var existing = await _repositoryWrapper.CourseEnrollment
                .GetEnrollment(enrollment.CourseId, enrollment.UserId);
            if (existing != null)
                throw new Exception($"User already enrolled in this course");

            // Устанавливаем дату записи
            enrollment.EnrollmentDate = DateTime.UtcNow;
            enrollment.IsActive = true;

            await _repositoryWrapper.CourseEnrollment.Create(enrollment);
            await _repositoryWrapper.Save();
            return enrollment;
        }

        public async Task Update(CourseEnrollment enrollment)
        {
            _repositoryWrapper.CourseEnrollment.Update(enrollment);
            await _repositoryWrapper.Save();
        }

        public async Task Delete(int id)
        {
            var enrollment = await GetById(id);
            await _repositoryWrapper.CourseEnrollment.Delete(enrollment);
            await _repositoryWrapper.Save();
        }

        public async Task<List<CourseEnrollment>> GetByCourse(int courseId)
        {
            return await _repositoryWrapper.CourseEnrollment.GetEnrollmentsByCourse(courseId);
        }

        public async Task<List<CourseEnrollment>> GetByUser(int userId)
        {
            return await _repositoryWrapper.CourseEnrollment.GetEnrollmentsByUser(userId);
        }

        public async Task<List<CourseEnrollment>> GetByRole(int courseId, string role)
        {
            return await _repositoryWrapper.CourseEnrollment.GetEnrollmentsByRole(courseId, role);
        }

        public async Task RemoveFromCourse(int courseId, int userId)
        {
            var enrollment = await _repositoryWrapper.CourseEnrollment
                .GetEnrollment(courseId, userId);

            if (enrollment == null)
                throw new Exception($"User not enrolled in this course");

            await _repositoryWrapper.CourseEnrollment.Delete(enrollment);
            await _repositoryWrapper.Save();
        }

        public async Task<int> GetStudentCount(int courseId)
        {
            return await _repositoryWrapper.CourseEnrollment.GetStudentCount(courseId);
        }

        public async Task<int> GetTeacherCount(int courseId)
        {
            return await _repositoryWrapper.CourseEnrollment.GetTeacherCount(courseId);
        }

        public async Task<bool> IsUserEnrolled(int courseId, int userId)
        {
            return await _repositoryWrapper.CourseEnrollment.IsUserEnrolled(courseId, userId);
        }

        public async Task<bool> IsUserTeacher(int courseId, int userId)
        {
            return await _repositoryWrapper.CourseEnrollment.IsUserEnrolledAsTeacher(courseId, userId);
        }

        public async Task<bool> IsUserStudent(int courseId, int userId)
        {
            return await _repositoryWrapper.CourseEnrollment.IsUserEnrolledAsStudent(courseId, userId);
        }

        public async Task<BulkEnrollmentResult> BulkEnroll(int courseId, List<int> userIds, string role)
        {
            var result = new BulkEnrollmentResult();
            var failedUserIds = new List<int>();

            foreach (var userId in userIds)
            {
                try
                {
                    // Проверяем существование пользователя
                    var user = await _repositoryWrapper.User
                        .FindByCondition(u => u.Id == userId);

                    if (!user.Any())
                    {
                        failedUserIds.Add(userId);
                        continue;
                    }

                    // Проверяем, не записан ли уже
                    var existing = await _repositoryWrapper.CourseEnrollment
                        .GetEnrollment(courseId, userId);

                    if (existing != null)
                    {
                        failedUserIds.Add(userId);
                        continue;
                    }

                    // Создаем запись
                    var enrollment = new CourseEnrollment
                    {
                        CourseId = courseId,
                        UserId = userId,
                        EnrollmentRole = role,
                        EnrollmentDate = DateTime.UtcNow,
                        IsActive = true
                    };

                    await _repositoryWrapper.CourseEnrollment.Create(enrollment);
                    result.SuccessCount++;
                }
                catch
                {
                    failedUserIds.Add(userId);
                }
            }

            if (result.SuccessCount > 0)
            {
                await _repositoryWrapper.Save();
            }

            result.FailedCount = failedUserIds.Count;
            result.FailedUserIds = failedUserIds;

            return result;
        }
    }
}