using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using Domain.Models;
using Classroom.Contracts.Assignment;

namespace BackendApi.Controllers
{
    /// <summary>
    /// Контроллер для управления заданиями
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        public AssignmentController(IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        /// <summary>
        /// Получить все задания
        /// </summary>
        /// <remarks>
        /// Возвращает список всех заданий в системе
        /// 
        /// Пример ответа:
        /// 
        ///     GET /api/Assignment
        ///     [
        ///       {
        ///         "id": 1,
        ///         "title": "Домашнее задание по математике",
        ///         "description": "Решить задачи на производные",
        ///         "courseId": 1,
        ///         "maxPoints": 100,
        ///         "dueDate": "2024-12-31T23:59:59Z",
        ///         "status": "published",
        ///         "assignmentType": "homework"
        ///       }
        ///     ]
        ///     
        /// </remarks>
        /// <returns>Список заданий</returns>
        /// <response code="200">Успешное получение списка заданий</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<Assignment>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var assignments = await _assignmentService.GetAll();
                return Ok(assignments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Получить задание по ID
        /// </summary>
        /// <remarks>
        /// Возвращает информацию о конкретном задании
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Assignment/1
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "id": 1,
        ///       "title": "Домашнее задание по математике",
        ///       "description": "Решить задачи на производные",
        ///       "instructions": "Решить все задачи из учебника стр. 45-50",
        ///       "courseId": 1,
        ///       "createdBy": 2,
        ///       "maxPoints": 100,
        ///       "dueDate": "2024-12-31T23:59:59Z",
        ///       "assignmentType": "homework",
        ///       "status": "published",
        ///       "createdAt": "2024-01-15T10:30:00Z"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID задания</param>
        /// <returns>Информация о задании</returns>
        /// <response code="200">Задание найдено</response>
        /// <response code="404">Задание не найдено</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Assignment), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var assignment = await _assignmentService.GetById(id);
                return Ok(assignment);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Assignment with id {id} not found" });

                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Получить задания по курсу
        /// </summary>
        /// <remarks>
        /// Возвращает все задания для указанного курса
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Assignment/course/1
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <returns>Список заданий курса</returns>
        /// <response code="200">Успешное получение заданий</response>
        /// <response code="400">Некорректный запрос</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet("course/{courseId}")]
        [ProducesResponseType(typeof(List<Assignment>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            try
            {
                if (courseId <= 0)
                    return BadRequest(new { message = "Invalid course ID" });

                var assignments = await _assignmentService.GetAssignmentsByCourse(courseId);
                return Ok(assignments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить задания по преподавателю
        /// </summary>
        /// <remarks>
        /// Возвращает все задания, созданные указанным преподавателем
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Assignment/teacher/2
        ///     
        /// </remarks>
        /// <param name="teacherId">ID преподавателя</param>
        /// <returns>Список заданий преподавателя</returns>
        /// <response code="200">Успешное получение заданий</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("teacher/{teacherId}")]
        [ProducesResponseType(typeof(List<Assignment>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByTeacher(int teacherId)
        {
            try
            {
                if (teacherId <= 0)
                    return BadRequest(new { message = "Invalid teacher ID" });

                var assignments = await _assignmentService.GetAssignmentsByTeacher(teacherId);
                return Ok(assignments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить задания для студента
        /// </summary>
        /// <remarks>
        /// Возвращает все задания, доступные для указанного студента (по курсам, на которые он записан)
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Assignment/student/3
        ///     
        /// </remarks>
        /// <param name="studentId">ID студента</param>
        /// <returns>Список заданий для студента</returns>
        /// <response code="200">Успешное получение заданий</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("student/{studentId}")]
        [ProducesResponseType(typeof(List<Assignment>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetForStudent(int studentId)
        {
            try
            {
                if (studentId <= 0)
                    return BadRequest(new { message = "Invalid student ID" });

                var assignments = await _assignmentService.GetAssignmentsForStudent(studentId);
                return Ok(assignments);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Создание нового задания
        /// </summary>
        /// <remarks>
        /// Создает новое задание в системе.
        /// 
        /// Типы заданий (assignmentType):
        /// - "homework" - Домашнее задание
        /// - "quiz" - Тест
        /// - "exam" - Экзамен
        /// - "project" - Проект
        /// - "material" - Учебный материал
        /// 
        /// Статусы (status):
        /// - "draft" - Черновик
        /// - "published" - Опубликовано
        /// - "scheduled" - Запланировано
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Assignment
        ///     {
        ///       "title": "Домашнее задание по математике",
        ///       "description": "Решить задачи на производные",
        ///       "instructions": "Решить все задачи из учебника стр. 45-50",
        ///       "courseId": 1,
        ///       "createdById": 2,
        ///       "maxPoints": 100,
        ///       "dueDate": "2024-12-31T23:59:59Z",
        ///       "assignmentType": "homework",
        ///       "status": "published"
        ///     }
        ///     
        /// </remarks>
        /// <param name="request">Данные для создания задания</param>
        /// <returns>Созданное задание</returns>
        /// <response code="201">Задание успешно создано</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Курс не найден</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPost]
        [ProducesResponseType(typeof(Assignment), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Create([FromBody] CreateAssignmentRequest request)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrEmpty(request.Title))
                    return BadRequest(new { message = "Title is required" });

                if (request.CourseId <= 0)
                    return BadRequest(new { message = "Invalid course ID" });

                if (request.CreatedById <= 0)
                    return BadRequest(new { message = "Invalid creator ID" });

                if (request.MaxPoints <= 0)
                    return BadRequest(new { message = "Max points must be greater than 0" });

                var assignment = new Assignment
                {
                    Title = request.Title,
                    Description = request.Description,
                    Instructions = request.Instructions,
                    CourseId = request.CourseId,
                    CreatedBy = request.CreatedById,
                    MaxPoints = request.MaxPoints,
                    DueDate = request.DueDate,
                    AssignmentType = request.AssignmentType,
                    Status = request.Status,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var createdAssignment = await _assignmentService.Create(assignment);
                return CreatedAtAction(nameof(GetById), new { id = createdAssignment.Id }, createdAssignment);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Обновление задания
        /// </summary>
        /// <remarks>
        /// Обновляет информацию о существующем задании
        /// 
        /// Пример запроса:
        /// 
        ///     PUT /api/Assignment/1
        ///     {
        ///       "title": "Обновленное задание по математике",
        ///       "description": "Решить задачи на интегралы",
        ///       "instructions": "Решить задачи 1-10",
        ///       "maxPoints": 50,
        ///       "dueDate": "2024-12-25T23:59:59Z",
        ///       "assignmentType": "quiz",
        ///       "status": "published"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID задания</param>
        /// <param name="request">Обновленные данные задания</param>
        /// <returns>Результат обновления</returns>
        /// <response code="200">Задание успешно обновлено</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Задание не найдено</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAssignmentRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.Title))
                    return BadRequest(new { message = "Title is required" });

                var assignment = await _assignmentService.GetById(id);

                assignment.Title = request.Title;
                assignment.Description = request.Description;
                assignment.Instructions = request.Instructions;
                assignment.MaxPoints = request.MaxPoints;
                assignment.DueDate = request.DueDate;
                assignment.AssignmentType = request.AssignmentType;
                assignment.Status = request.Status;
                assignment.UpdatedAt = DateTime.UtcNow;

                await _assignmentService.Update(assignment);
                return Ok(new
                {
                    message = "Assignment updated successfully",
                    assignmentId = assignment.Id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Assignment with id {id} not found" });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Удаление задания
        /// </summary>
        /// <remarks>
        /// Удаляет задание из системы.
        /// Внимание: это действие необратимо! Все связанные отправки и оценки также будут удалены.
        /// 
        /// Пример запроса:
        /// 
        ///     DELETE /api/Assignment/1
        ///     
        /// </remarks>
        /// <param name="id">ID задания для удаления</param>
        /// <returns>Результат удаления</returns>
        /// <response code="200">Задание успешно удалено</response>
        /// <response code="404">Задание не найдено</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _assignmentService.Delete(id);
                return Ok(new
                {
                    message = "Assignment deleted successfully",
                    assignmentId = id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"Assignment with id {id} not found" });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Отправить решение задания
        /// </summary>
        /// <remarks>
        /// Студент отправляет решение задания. Можно отправить текстовое решение или прикрепить файл.
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Assignment/1/submit/3
        ///     {
        ///       "submissionText": "Решение задачи...",
        ///       "submissionFileUrl": "https://example.com/file.pdf",
        ///       "submissionFileName": "my_solution.pdf"
        ///     }
        ///     
        /// </remarks>
        /// <param name="assignmentId">ID задания</param>
        /// <param name="studentId">ID студента</param>
        /// <param name="request">Данные отправки</param>
        /// <returns>Информация об отправке</returns>
        /// <response code="200">Решение успешно отправлено</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="409">Решение уже отправлено</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPost("{assignmentId}/submit/{studentId}")]
        [ProducesResponseType(typeof(Submission), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> SubmitAssignment(int assignmentId, int studentId, [FromBody] SubmitAssignmentRequest request)
        {
            try
            {
                if (assignmentId <= 0 || studentId <= 0)
                    return BadRequest(new { message = "Invalid assignment or student ID" });

                if (string.IsNullOrEmpty(request.SubmissionText) && string.IsNullOrEmpty(request.SubmissionFileUrl))
                    return BadRequest(new { message = "Either submission text or file must be provided" });

                var submission = new Submission
                {
                    SubmissionText = request.SubmissionText,
                    SubmissionFileUrl = request.SubmissionFileUrl,
                    SubmissionFileName = request.SubmissionFileName,
                    SubmittedAt = DateTime.UtcNow,
                    Status = "submitted"
                };

                var result = await _assignmentService.SubmitAssignment(assignmentId, studentId, submission);
                return Ok(new
                {
                    message = "Assignment submitted successfully",
                    submission = result
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already submitted"))
                    return Conflict(new { message = ex.Message });

                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить все отправки для задания
        /// </summary>
        /// <remarks>
        /// Возвращает список всех отправок (решений) для указанного задания.
        /// Доступно только для преподавателей курса.
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Assignment/1/submissions
        ///     
        /// </remarks>
        /// <param name="assignmentId">ID задания</param>
        /// <returns>Список отправок</returns>
        /// <response code="200">Успешное получение отправок</response>
        /// <response code="400">Некорректный запрос</response>
        /// <response code="403">Доступ запрещен</response>
        [HttpGet("{assignmentId}/submissions")]
        [ProducesResponseType(typeof(List<Submission>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> GetSubmissions(int assignmentId)
        {
            try
            {
                if (assignmentId <= 0)
                    return BadRequest(new { message = "Invalid assignment ID" });

                var submissions = await _assignmentService.GetSubmissions(assignmentId);
                return Ok(submissions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить задания с фильтрацией по статусу
        /// </summary>
        /// <remarks>
        /// Возвращает задания с указанным статусом (draft, published, scheduled)
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Assignment/status/published
        ///     
        /// </remarks>
        /// <param name="status">Статус задания</param>
        /// <returns>Список заданий с указанным статусом</returns>
        [HttpGet("status/{status}")]
        [ProducesResponseType(typeof(List<Assignment>), 200)]
        public async Task<IActionResult> GetByStatus(string status)
        {
            try
            {
                var allAssignments = await _assignmentService.GetAll();
                var filteredAssignments = allAssignments
                    .Where(a => a.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                    .ToList();

                return Ok(filteredAssignments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}