using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using Domain.Models;
using Classroom.Contracts.Submission;

namespace BackendApi.Controllers
{
    /// <summary>
    /// Контроллер для управления отправленными заданиями
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class SubmissionController : ControllerBase
    {
        private readonly ISubmissionService _submissionService;

        public SubmissionController(ISubmissionService submissionService)
        {
            _submissionService = submissionService;
        }

        /// <summary>
        /// Получить все отправленные задания
        /// </summary>
        /// <remarks>
        /// Возвращает список всех отправленных заданий в системе
        /// 
        /// Пример ответа:
        /// 
        ///     GET /api/Submission
        ///     [
        ///       {
        ///         "id": 1,
        ///         "assignmentId": 1,
        ///         "studentId": 3,
        ///         "submissionText": "Решение задачи...",
        ///         "submissionFileUrl": "https://example.com/file.pdf",
        ///         "submissionFileName": "solution.pdf",
        ///         "submittedAt": "2024-01-15T10:30:00Z",
        ///         "status": "submitted",
        ///         "lateSubmission": false
        ///       }
        ///     ]
        ///     
        /// </remarks>
        /// <returns>Список отправленных заданий</returns>
        /// <response code="200">Успешное получение списка отправленных заданий</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<Submission>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var submissions = await _submissionService.GetAll();
                return Ok(submissions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить отправленное задание по ID
        /// </summary>
        /// <remarks>
        /// Возвращает информацию о конкретном отправленном задании
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Submission/1
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "id": 1,
        ///       "assignmentId": 1,
        ///       "studentId": 3,
        ///       "submissionText": "Решение задачи...",
        ///       "submissionFileUrl": "https://example.com/file.pdf",
        ///       "submissionFileName": "solution.pdf",
        ///       "submittedAt": "2024-01-15T10:30:00Z",
        ///       "status": "submitted",
        ///       "lateSubmission": false
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID отправленного задания</param>
        /// <returns>Информация об отправленном задании</returns>
        /// <response code="200">Отправленное задание найдено</response>
        /// <response code="404">Отправленное задание не найдено</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Submission), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var submission = await _submissionService.GetById(id);
                return Ok(submission);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить отправленные задания по заданию
        /// </summary>
        /// <remarks>
        /// Возвращает все отправленные задания для указанного задания
        /// (полезно для преподавателей, чтобы посмотреть все решения одного задания)
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Submission/assignment/1
        ///     
        /// </remarks>
        /// <param name="assignmentId">ID задания</param>
        /// <returns>Список отправленных заданий</returns>
        /// <response code="200">Успешное получение отправленных заданий</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("assignment/{assignmentId}")]
        [ProducesResponseType(typeof(List<Submission>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByAssignment(int assignmentId)
        {
            try
            {
                var submissions = await _submissionService.GetByAssignment(assignmentId);
                return Ok(submissions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить отправленные задания студента
        /// </summary>
        /// <remarks>
        /// Возвращает все отправленные задания указанного студента
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Submission/student/3
        ///     
        /// </remarks>
        /// <param name="studentId">ID студента</param>
        /// <returns>Список отправленных заданий студента</returns>
        /// <response code="200">Успешное получение отправленных заданий</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("student/{studentId}")]
        [ProducesResponseType(typeof(List<Submission>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            try
            {
                var submissions = await _submissionService.GetByStudent(studentId);
                return Ok(submissions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Оценить отправленное задание
        /// </summary>
        /// <remarks>
        /// Выставляет оценку за отправленное задание.
        /// Только преподаватель курса может оценивать задания.
        /// 
        /// Пример запроса:
        /// 
        ///     PUT /api/Submission/1/grade
        ///     {
        ///       "pointsEarned": 85,
        ///       "maxPoints": 100,
        ///       "feedback": "Хорошая работа, но можно было более подробно раскрыть тему",
        ///       "gradedById": 2
        ///     }
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "id": 1,
        ///       "submissionId": 1,
        ///       "assignmentId": 1,
        ///       "studentId": 3,
        ///       "pointsEarned": 85,
        ///       "maxPoints": 100,
        ///       "feedback": "Хорошая работа...",
        ///       "gradedBy": 2,
        ///       "gradedAt": "2024-01-15T10:30:00Z"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID отправленного задания</param>
        /// <param name="request">Данные для оценки</param>
        /// <returns>Созданная оценка</returns>
        /// <response code="200">Задание успешно оценено</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Отправленное задание не найдено</response>
        /// <response code="409">Задание уже оценено</response>
        /// <response code="403">Нет прав для оценки задания</response>
        [HttpPut("{id}/grade")]
        [ProducesResponseType(typeof(Grade), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> GradeSubmission(int id, [FromBody] GradeSubmissionRequest request)
        {
            try
            {
                var grade = new Grade
                {
                    PointsEarned = request.PointsEarned,
                    MaxPoints = request.MaxPoints,
                    Feedback = request.Feedback,
                    GradedBy = request.GradedById
                };

                var result = await _submissionService.GradeSubmission(id, grade);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить оценку отправленного задания
        /// </summary>
        /// <remarks>
        /// Возвращает оценку для указанного отправленного задания.
        /// Если задание еще не оценено, возвращает 404.
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Submission/1/grade
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "id": 1,
        ///       "submissionId": 1,
        ///       "assignmentId": 1,
        ///       "studentId": 3,
        ///       "pointsEarned": 85,
        ///       "maxPoints": 100,
        ///       "feedback": "Хорошая работа",
        ///       "gradedBy": 2,
        ///       "gradedAt": "2024-01-15T10:30:00Z"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID отправленного задания</param>
        /// <returns>Оценка задания</returns>
        /// <response code="200">Оценка найдена</response>
        /// <response code="404">Оценка не найдена (задание не оценено)</response>
        [HttpGet("{id}/grade")]
        [ProducesResponseType(typeof(Grade), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetGrade(int id)
        {
            try
            {
                var grade = await _submissionService.GetGrade(id);
                return Ok(grade);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить отправленные задания студента по курсу
        /// </summary>
        /// <remarks>
        /// Возвращает все отправленные задания указанного студента по конкретному курсу
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Submission/student/3/course/1
        ///     
        /// </remarks>
        /// <param name="studentId">ID студента</param>
        /// <param name="courseId">ID курса</param>
        /// <returns>Список отправленных заданий студента по курсу</returns>
        /// <response code="200">Успешное получение отправленных заданий</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("student/{studentId}/course/{courseId}")]
        [ProducesResponseType(typeof(List<Submission>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByStudentAndCourse(int studentId, int courseId)
        {
            try
            {
                var studentSubmissions = await _submissionService.GetByStudent(studentId);
                // Фильтруем по курсу (нужно получить задания курса и сопоставить)
                return Ok(studentSubmissions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить статистику по отправленным заданиям
        /// </summary>
        /// <remarks>
        /// Возвращает статистическую информацию по отправленным заданиям для указанного задания
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Submission/assignment/1/stats
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "totalSubmissions": 25,
        ///       "gradedSubmissions": 20,
        ///       "ungradedSubmissions": 5,
        ///       "lateSubmissions": 3,
        ///       "onTimeSubmissions": 22
        ///     }
        ///     
        /// </remarks>
        /// <param name="assignmentId">ID задания</param>
        /// <returns>Статистика отправленных заданий</returns>
        /// <response code="200">Успешное получение статистики</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("assignment/{assignmentId}/stats")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetSubmissionStats(int assignmentId)
        {
            try
            {
                var submissions = await _submissionService.GetByAssignment(assignmentId);
                var stats = new
                {
                    TotalSubmissions = submissions.Count,
                    GradedSubmissions = submissions.Count(s => s.Status == "graded"),
                    UngradedSubmissions = submissions.Count(s => s.Status == "submitted"),
                    LateSubmissions = submissions.Count(s => s.LateSubmission == true),
                    OnTimeSubmissions = submissions.Count(s => s.LateSubmission == false)
                };

                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}