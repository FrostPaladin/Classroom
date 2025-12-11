using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using Domain.Models;
using Classroom.Contracts.Enrollment;

namespace BackendApi.Controllers
{
    /// <summary>
    /// Контроллер для управления записями на курсы
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        /// <summary>
        /// Получить все записи на курсы
        /// </summary>
        /// <remarks>
        /// Возвращает список всех записей студентов и преподавателей на курсы
        /// 
        /// Пример ответа:
        /// 
        ///     GET /api/Enrollment
        ///     [
        ///       {
        ///         "id": 1,
        ///         "courseId": 1,
        ///         "userId": 3,
        ///         "enrollmentRole": "student",
        ///         "enrollmentDate": "2024-01-15T10:30:00Z",
        ///         "isActive": true
        ///       }
        ///     ]
        ///     
        /// </remarks>
        /// <returns>Список записей на курсы</returns>
        /// <response code="200">Успешное получение списка записей</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<CourseEnrollment>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var enrollments = await _enrollmentService.GetAll();
                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить запись по ID
        /// </summary>
        /// <remarks>
        /// Возвращает информацию о конкретной записи на курс
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Enrollment/1
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "id": 1,
        ///       "courseId": 1,
        ///       "userId": 3,
        ///       "enrollmentRole": "student",
        ///       "enrollmentDate": "2024-01-15T10:30:00Z",
        ///       "isActive": true
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID записи</param>
        /// <returns>Информация о записи</returns>
        /// <response code="200">Запись найдена</response>
        /// <response code="404">Запись не найдена</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CourseEnrollment), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var enrollment = await _enrollmentService.GetById(id);
                return Ok(enrollment);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить записи по курсу
        /// </summary>
        /// <remarks>
        /// Возвращает все записи (студентов и преподавателей) для указанного курса
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Enrollment/course/1
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <returns>Список записей на курс</returns>
        /// <response code="200">Успешное получение записей</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("course/{courseId}")]
        [ProducesResponseType(typeof(List<CourseEnrollment>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            try
            {
                var enrollments = await _enrollmentService.GetByCourse(courseId);
                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить записи по пользователю
        /// </summary>
        /// <remarks>
        /// Возвращает все курсы, на которые записан указанный пользователь
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Enrollment/user/3
        ///     
        /// </remarks>
        /// <param name="userId">ID пользователя</param>
        /// <returns>Список записей пользователя</returns>
        /// <response code="200">Успешное получение записей</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(List<CourseEnrollment>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByUser(int userId)
        {
            try
            {
                var enrollments = await _enrollmentService.GetByUser(userId);
                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить записи по роли на курсе
        /// </summary>
        /// <remarks>
        /// Возвращает всех пользователей с указанной ролью на курсе (student или teacher)
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Enrollment/course/1/role/student
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <param name="role">Роль (student или teacher)</param>
        /// <returns>Список записей с указанной ролью</returns>
        /// <response code="200">Успешное получение записей</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("course/{courseId}/role/{role}")]
        [ProducesResponseType(typeof(List<CourseEnrollment>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByRole(int courseId, string role)
        {
            try
            {
                var enrollments = await _enrollmentService.GetByRole(courseId, role);
                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить статистику курса
        /// </summary>
        /// <remarks>
        /// Возвращает статистическую информацию о записях на курс: количество студентов и преподавателей
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Enrollment/course/1/stats
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "studentCount": 25,
        ///       "teacherCount": 2,
        ///       "totalParticipants": 27
        ///     }
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <returns>Статистика записей на курс</returns>
        /// <response code="200">Успешное получение статистики</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("course/{courseId}/stats")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetCourseStats(int courseId)
        {
            try
            {
                var studentCount = await _enrollmentService.GetStudentCount(courseId);
                var teacherCount = await _enrollmentService.GetTeacherCount(courseId);

                return Ok(new
                {
                    StudentCount = studentCount,
                    TeacherCount = teacherCount,
                    TotalParticipants = studentCount + teacherCount
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Создание новой записи на курс
        /// </summary>
        /// <remarks>
        /// Создает новую запись пользователя на курс с указанной ролью
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Enrollment
        ///     {
        ///       "courseId": 1,
        ///       "userId": 3,
        ///       "enrollmentRole": "student"
        ///     }
        ///     
        /// </remarks>
        /// <param name="request">Данные для создания записи</param>
        /// <returns>Созданная запись</returns>
        /// <response code="201">Запись успешно создана</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Курс или пользователь не найден</response>
        /// <response code="409">Пользователь уже записан на этот курс</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPost]
        [ProducesResponseType(typeof(CourseEnrollment), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Create([FromBody] CreateEnrollmentRequest request)
        {
            try
            {
                var enrollment = new CourseEnrollment
                {
                    CourseId = request.CourseId,
                    UserId = request.UserId,
                    EnrollmentRole = request.EnrollmentRole,
                    EnrollmentDate = DateTime.UtcNow,
                    IsActive = true
                };

                var createdEnrollment = await _enrollmentService.Create(enrollment);
                return CreatedAtAction(nameof(GetById), new { id = createdEnrollment.Id }, createdEnrollment);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Обновление записи на курс
        /// </summary>
        /// <remarks>
        /// Обновляет информацию о существующей записи на курс (например, меняет роль или активность)
        /// 
        /// Пример запроса:
        /// 
        ///     PUT /api/Enrollment/1
        ///     {
        ///       "enrollmentRole": "teacher",
        ///       "isActive": true
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID записи</param>
        /// <param name="request">Обновленные данные записи</param>
        /// <returns>Результат обновления</returns>
        /// <response code="200">Запись успешно обновлена</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Запись не найдена</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEnrollmentRequest request)
        {
            try
            {
                var enrollment = await _enrollmentService.GetById(id);

                enrollment.EnrollmentRole = request.EnrollmentRole;
                enrollment.IsActive = request.IsActive;

                await _enrollmentService.Update(enrollment);
                return Ok(new { message = "Enrollment updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Удаление записи на курс
        /// </summary>
        /// <remarks>
        /// Удаляет запись пользователя на курс.
        /// Внимание: пользователь потеряет доступ к курсу и всем его материалам!
        /// 
        /// Пример запроса:
        /// 
        ///     DELETE /api/Enrollment/1
        ///     
        /// </remarks>
        /// <param name="id">ID записи для удаления</param>
        /// <returns>Результат удаления</returns>
        /// <response code="200">Запись успешно удалена</response>
        /// <response code="404">Запись не найдена</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _enrollmentService.Delete(id);
                return Ok(new { message = "Enrollment deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Удалить пользователя из курса
        /// </summary>
        /// <remarks>
        /// Удаляет пользователя из курса по ID курса и ID пользователя
        /// 
        /// Пример запроса:
        /// 
        ///     DELETE /api/Enrollment/course/1/user/3
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <param name="userId">ID пользователя</param>
        /// <returns>Результат удаления</returns>
        /// <response code="200">Пользователь успешно удален с курса</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Запись не найдена</response>
        [HttpDelete("course/{courseId}/user/{userId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RemoveFromCourse(int courseId, int userId)
        {
            try
            {
                await _enrollmentService.RemoveFromCourse(courseId, userId);
                return Ok(new { message = "User removed from course" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Проверить запись пользователя на курс
        /// </summary>
        /// <remarks>
        /// Проверяет, записан ли пользователь на курс, и возвращает информацию о его роли
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Enrollment/course/1/user/3/check
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "isEnrolled": true,
        ///       "isTeacher": false,
        ///       "isStudent": true,
        ///       "role": "student"
        ///     }
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <param name="userId">ID пользователя</param>
        /// <returns>Информация о записи</returns>
        /// <response code="200">Успешная проверка</response>
        /// <response code="400">Некорректные данные</response>
        [HttpGet("course/{courseId}/user/{userId}/check")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> CheckEnrollment(int courseId, int userId)
        {
            try
            {
                var isEnrolled = await _enrollmentService.IsUserEnrolled(courseId, userId);
                var isTeacher = await _enrollmentService.IsUserTeacher(courseId, userId);
                var isStudent = await _enrollmentService.IsUserStudent(courseId, userId);

                return Ok(new
                {
                    IsEnrolled = isEnrolled,
                    IsTeacher = isTeacher,
                    IsStudent = isStudent,
                    Role = isTeacher ? "teacher" : (isStudent ? "student" : "not enrolled")
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Массовая запись пользователей на курс
        /// </summary>
        /// <remarks>
        /// Записывает нескольких пользователей на курс одной операцией
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Enrollment/course/1/bulk-enroll
        ///     {
        ///       "userIds": [3, 4, 5],
        ///       "role": "student"
        ///     }
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "message": "Successfully enrolled 2 users",
        ///       "failedCount": 1,
        ///       "failedUserIds": [5]
        ///     }
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <param name="request">Данные для массовой записи</param>
        /// <returns>Результат массовой записи</returns>
        /// <response code="200">Массовая запись завершена</response>
        /// <response code="400">Некорректные данные</response>
        [HttpPost("course/{courseId}/bulk-enroll")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> BulkEnroll(int courseId, [FromBody] BulkEnrollmentRequest request)
        {
            try
            {
                var result = await _enrollmentService.BulkEnroll(courseId, request.UserIds, request.Role);
                return Ok(new
                {
                    message = $"Successfully enrolled {result.SuccessCount} users",
                    failedCount = result.FailedCount,
                    failedUserIds = result.FailedUserIds
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}