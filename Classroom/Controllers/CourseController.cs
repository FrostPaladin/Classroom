using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using Domain.Models;
using Classroom.Contracts.Course;

namespace BackendApi.Controllers
{
    /// <summary>
    /// Контроллер для управления курсами
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        /// <summary>
        /// Получить все курсы
        /// </summary>
        /// <remarks>
        /// Возвращает список всех курсов в системе
        /// 
        /// Пример ответа:
        /// 
        ///     GET /api/Course
        ///     [
        ///       {
        ///         "id": 1,
        ///         "title": "Математический анализ",
        ///         "description": "Курс по математическому анализу для первого курса",
        ///         "subject": "Математика",
        ///         "classCode": "MATH101",
        ///         "createdById": 2,
        ///         "isArchived": false,
        ///         "createdAt": "2024-01-15T10:30:00Z"
        ///       }
        ///     ]
        ///     
        /// </remarks>
        /// <returns>Список курсов</returns>
        /// <response code="200">Успешное получение списка курсов</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<Course>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var courses = await _courseService.GetAll();
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Получить курс по ID
        /// </summary>
        /// <remarks>
        /// Возвращает информацию о конкретном курсе
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Course/1
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "id": 1,
        ///       "title": "Математический анализ",
        ///       "description": "Курс по математическому анализу для первого курса",
        ///       "subject": "Математика",
        ///       "section": "A",
        ///       "room": "101",
        ///       "classCode": "MATH101",
        ///       "themeColor": "#1a73e8",
        ///       "createdById": 2,
        ///       "isArchived": false,
        ///       "createdAt": "2024-01-15T10:30:00Z",
        ///       "updatedAt": "2024-01-15T10:30:00Z"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID курса</param>
        /// <returns>Информация о курсе</returns>
        /// <response code="200">Курс найден</response>
        /// <response code="404">Курс не найден</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Course), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var course = await _courseService.GetById(id);
                return Ok(course);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Course with id {id} not found" });

                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Получить курс по коду класса
        /// </summary>
        /// <remarks>
        /// Возвращает курс по уникальному коду класса (например, "MATH101")
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Course/code/MATH101
        ///     
        /// </remarks>
        /// <param name="classCode">Уникальный код класса</param>
        /// <returns>Информация о курсе</returns>
        /// <response code="200">Курс найден</response>
        /// <response code="404">Курс не найден</response>
        [HttpGet("code/{classCode}")]
        [ProducesResponseType(typeof(Course), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByClassCode(string classCode)
        {
            try
            {
                if (string.IsNullOrEmpty(classCode))
                    return BadRequest(new { message = "Class code is required" });

                var course = await _courseService.GetByClassCode(classCode);
                return Ok(course);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить курсы пользователя
        /// </summary>
        /// <remarks>
        /// Возвращает все курсы, в которых участвует указанный пользователь (как студент или преподаватель)
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Course/user/3
        ///     
        /// </remarks>
        /// <param name="userId">ID пользователя</param>
        /// <returns>Список курсов пользователя</returns>
        /// <response code="200">Успешное получение курсов</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("user/{userId}")]
        [ProducesResponseType(typeof(List<Course>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetCoursesByUser(int userId)
        {
            try
            {
                if (userId <= 0)
                    return BadRequest(new { message = "Invalid user ID" });

                var courses = await _courseService.GetCoursesByUser(userId);
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить курсы преподавателя
        /// </summary>
        /// <remarks>
        /// Возвращает все курсы, которые ведет указанный преподаватель
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Course/teacher/2
        ///     
        /// </remarks>
        /// <param name="teacherId">ID преподавателя</param>
        /// <returns>Список курсов преподавателя</returns>
        /// <response code="200">Успешное получение курсов</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("teacher/{teacherId}")]
        [ProducesResponseType(typeof(List<Course>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetCoursesByTeacher(int teacherId)
        {
            try
            {
                if (teacherId <= 0)
                    return BadRequest(new { message = "Invalid teacher ID" });

                var courses = await _courseService.GetCoursesByTeacher(teacherId);
                return Ok(courses);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Создание нового курса
        /// </summary>
        /// <remarks>
        /// Создает новый курс в системе. ClassCode должен быть уникальным.
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Course
        ///     {
        ///       "title": "Математический анализ",
        ///       "description": "Курс по математическому анализу для первого курса",
        ///       "subject": "Математика",
        ///       "section": "A",
        ///       "room": "101",
        ///       "classCode": "MATH101",
        ///       "themeColor": "#1a73e8",
        ///       "createdById": 2
        ///     }
        ///     
        /// </remarks>
        /// <param name="request">Данные для создания курса</param>
        /// <returns>Созданный курс</returns>
        /// <response code="201">Курс успешно создан</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="409">Курс с таким кодом уже существует</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPost]
        [ProducesResponseType(typeof(Course), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Create([FromBody] CreateCourseRequest request)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrEmpty(request.Title))
                    return BadRequest(new { message = "Title is required" });

                if (string.IsNullOrEmpty(request.ClassCode))
                    return BadRequest(new { message = "Class code is required" });

                if (request.CreatedBy <= 0)
                    return BadRequest(new { message = "Invalid creator ID" });

                var course = new Course
                {
                    Title = request.Title,
                    Description = request.Description,
                    Subject = request.Subject,
                    Section = request.Section,
                    Room = request.Room,
                    ClassCode = request.ClassCode,
                    ThemeColor = request.ThemeColor,
                    CreatedBy = request.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var createdCourse = await _courseService.Create(course);
                return CreatedAtAction(nameof(GetById), new { id = createdCourse.Id }, createdCourse);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already exists"))
                    return Conflict(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Обновление курса
        /// </summary>
        /// <remarks>
        /// Обновляет информацию о существующем курсе
        /// 
        /// Пример запроса:
        /// 
        ///     PUT /api/Course/1
        ///     {
        ///       "title": "Обновленный курс математики",
        ///       "description": "Обновленный курс по математическому анализу",
        ///       "subject": "Высшая математика",
        ///       "section": "B",
        ///       "room": "202",
        ///       "classCode": "MATH102",
        ///       "themeColor": "#FF5733",
        ///       "isArchived": false
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID курса</param>
        /// <param name="request">Обновленные данные курса</param>
        /// <returns>Результат обновления</returns>
        /// <response code="200">Курс успешно обновлен</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Курс не найден</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCourseRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Title))
                    return BadRequest(new { message = "Title is required" });

                var course = await _courseService.GetById(id);

                course.Title = request.Title;
                course.Description = request.Description;
                course.Subject = request.Subject;
                course.Section = request.Section;
                course.Room = request.Room;
                course.ClassCode = request.ClassCode;
                course.ThemeColor = request.ThemeColor;
                course.IsArchived = request.IsArchived;
                course.UpdatedAt = DateTime.UtcNow;

                await _courseService.Update(course);
                return Ok(new
                {
                    message = "Course updated successfully",
                    courseId = course.Id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Course with id {id} not found" });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Удаление курса
        /// </summary>
        /// <remarks>
        /// Удаляет курс из системы.
        /// Внимание: это действие необратимо! Все связанные задания, отправки и записи также будут удалены.
        /// Рекомендуется архивировать курс вместо удаления.
        /// 
        /// Пример запроса:
        /// 
        ///     DELETE /api/Course/1
        ///     
        /// </remarks>
        /// <param name="id">ID курса для удаления</param>
        /// <returns>Результат удаления</returns>
        /// <response code="200">Курс успешно удален</response>
        /// <response code="404">Курс не найден</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _courseService.Delete(id);
                return Ok(new
                {
                    message = "Course deleted successfully",
                    courseId = id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Course with id {id} not found" });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Записать студента на курс
        /// </summary>
        /// <remarks>
        /// Добавляет студента на курс. Студент получает доступ к материалам и заданиям курса.
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Course/1/enroll/3
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <param name="studentId">ID студента</param>
        /// <returns>Результат записи</returns>
        /// <response code="200">Студент успешно записан на курс</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Курс или студент не найден</response>
        /// <response code="409">Студент уже записан на этот курс</response>
        [HttpPost("{courseId}/enroll/{studentId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> EnrollStudent(int courseId, int studentId)
        {
            try
            {
                if (courseId <= 0 || studentId <= 0)
                    return BadRequest(new { message = "Invalid course or student ID" });

                var course = await _courseService.AddStudentToCourse(courseId, studentId);
                return Ok(new
                {
                    message = "Student enrolled successfully",
                    courseId = courseId,
                    studentId = studentId,
                    courseTitle = course.Title
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = ex.Message });

                if (ex.Message.Contains("already enrolled"))
                    return Conflict(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Отменить запись студента на курс
        /// </summary>
        /// <remarks>
        /// Удаляет студента из курса. Студент теряет доступ к материалам и заданиям курса.
        /// 
        /// Пример запроса:
        /// 
        ///     DELETE /api/Course/1/unenroll/3
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <param name="studentId">ID студента</param>
        /// <returns>Результат отмены записи</returns>
        /// <response code="200">Студент успешно удален с курса</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Курс или запись не найдена</response>
        [HttpDelete("{courseId}/unenroll/{studentId}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> UnenrollStudent(int courseId, int studentId)
        {
            try
            {
                if (courseId <= 0 || studentId <= 0)
                    return BadRequest(new { message = "Invalid course or student ID" });

                var course = await _courseService.RemoveStudentFromCourse(courseId, studentId);
                return Ok(new
                {
                    message = "Student removed from course successfully",
                    courseId = courseId,
                    studentId = studentId
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить студентов курса
        /// </summary>
        /// <remarks>
        /// Возвращает список всех студентов, записанных на указанный курс
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Course/1/students
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <returns>Список студентов курса</returns>
        /// <response code="200">Успешное получение студентов</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("{courseId}/students")]
        [ProducesResponseType(typeof(List<User>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetCourseStudents(int courseId)
        {
            try
            {
                if (courseId <= 0)
                    return BadRequest(new { message = "Invalid course ID" });

                var students = await _courseService.GetCourseStudents(courseId);
                return Ok(students);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить преподавателей курса
        /// </summary>
        /// <remarks>
        /// Возвращает список всех преподавателей, ведущих указанный курс
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Course/1/teachers
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <returns>Список преподавателей курса</returns>
        /// <response code="200">Успешное получение преподавателей</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("{courseId}/teachers")]
        [ProducesResponseType(typeof(List<User>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetCourseTeachers(int courseId)
        {
            try
            {
                if (courseId <= 0)
                    return BadRequest(new { message = "Invalid course ID" });

                var teachers = await _courseService.GetCourseTeachers(courseId);
                return Ok(teachers);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Архивировать курс
        /// </summary>
        /// <remarks>
        /// Архивирует курс. Архивные курсы скрыты из основного списка, но сохраняют все данные.
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Course/1/archive
        ///     
        /// </remarks>
        /// <param name="id">ID курса</param>
        /// <returns>Результат архивации</returns>
        /// <response code="200">Курс успешно архивирован</response>
        /// <response code="404">Курс не найден</response>
        [HttpPost("{id}/archive")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ArchiveCourse(int id)
        {
            try
            {
                var course = await _courseService.GetById(id);
                course.IsArchived = true;
                course.UpdatedAt = DateTime.UtcNow;

                await _courseService.Update(course);
                return Ok(new
                {
                    message = "Course archived successfully",
                    courseId = id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Course with id {id} not found" });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Восстановить курс из архива
        /// </summary>
        /// <remarks>
        /// Восстанавливает архивный курс. Курс снова становится видимым в основном списке.
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Course/1/restore
        ///     
        /// </remarks>
        /// <param name="id">ID курса</param>
        /// <returns>Результат восстановления</returns>
        /// <response code="200">Курс успешно восстановлен</response>
        /// <response code="404">Курс не найден</response>
        [HttpPost("{id}/restore")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> RestoreCourse(int id)
        {
            try
            {
                var course = await _courseService.GetById(id);
                course.IsArchived = false;
                course.UpdatedAt = DateTime.UtcNow;

                await _courseService.Update(course);
                return Ok(new
                {
                    message = "Course restored successfully",
                    courseId = id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Course with id {id} not found" });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить статистику курса
        /// </summary>
        /// <remarks>
        /// Возвращает статистическую информацию о курсе: количество студентов, преподавателей, заданий
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Course/1/stats
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "studentCount": 25,
        ///       "teacherCount": 2,
        ///       "assignmentCount": 10,
        ///       "activeAssignments": 8,
        ///       "archivedAssignments": 2
        ///     }
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <returns>Статистика курса</returns>
        [HttpGet("{courseId}/stats")]
        [ProducesResponseType(typeof(object), 200)]
        public async Task<IActionResult> GetCourseStats(int courseId)
        {
            try
            {
                var students = await _courseService.GetCourseStudents(courseId);
                var teachers = await _courseService.GetCourseTeachers(courseId);

                // Здесь можно добавить получение статистики по заданиям
                var course = await _courseService.GetById(courseId);

                return Ok(new
                {
                    StudentCount = students.Count,
                    TeacherCount = teachers.Count,
                    CourseTitle = course.Title,
                    CourseCode = course.ClassCode,
                    IsArchived = course.IsArchived,
                    CreatedAt = course.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}