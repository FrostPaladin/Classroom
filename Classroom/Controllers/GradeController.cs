using Microsoft.AspNetCore.Mvc;
using Domain.Interfaces;
using Domain.Models;
using Classroom.Contracts.Grade;

namespace BackendApi.Controllers
{
    /// <summary>
    /// Контроллер для управления оценками
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class GradeController : ControllerBase
    {
        private readonly IGradeService _gradeService;

        public GradeController(IGradeService gradeService)
        {
            _gradeService = gradeService;
        }

        /// <summary>
        /// Получить все оценки
        /// </summary>
        /// <remarks>
        /// Возвращает список всех оценок в системе
        /// 
        /// Пример ответа:
        /// 
        ///     GET /api/Grade
        ///     [
        ///       {
        ///         "id": 1,
        ///         "submissionId": 1,
        ///         "assignmentId": 1,
        ///         "studentId": 3,
        ///         "pointsEarned": 85,
        ///         "maxPoints": 100,
        ///         "feedback": "Хорошая работа",
        ///         "gradedById": 2,
        ///         "gradedAt": "2024-01-15T10:30:00Z",
        ///         "createdAt": "2024-01-15T10:30:00Z"
        ///       }
        ///     ]
        ///     
        /// </remarks>
        /// <returns>Список оценок</returns>
        /// <response code="200">Успешное получение списка оценок</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<GradeResponse>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var grades = await _gradeService.GetAll();
                var response = grades.Select(g => new GradeResponse
                {
                    Id = g.Id,
                    SubmissionId = g.SubmissionId,
                    AssignmentId = g.AssignmentId,
                    StudentId = g.StudentId,
                    PointsEarned = g.PointsEarned,
                    MaxPoints = g.MaxPoints,
                    Feedback = g.Feedback,
                    GradedById = g.GradedBy,
                    GradedAt = g.GradedAt,
                    CreatedAt = DateTime.UtcNow,
                });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить оценку по ID
        /// </summary>
        /// <remarks>
        /// Возвращает информацию о конкретной оценке
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Grade/1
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
        ///       "gradedById": 2,
        ///       "gradedAt": "2024-01-15T10:30:00Z",
        ///       "createdAt": "2024-01-15T10:30:00Z"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID оценки</param>
        /// <returns>Информация об оценке</returns>
        /// <response code="200">Оценка найдена</response>
        /// <response code="404">Оценка не найдена</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GradeResponse), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var grade = await _gradeService.GetById(id);
                var response = new GradeResponse
                {
                    Id = grade.Id,
                    SubmissionId = grade.SubmissionId,
                    AssignmentId = grade.AssignmentId,
                    StudentId = grade.StudentId,
                    PointsEarned = grade.PointsEarned,
                    MaxPoints = grade.MaxPoints,
                    Feedback = grade.Feedback,
                    GradedById = grade.GradedBy,
                    GradedAt = grade.GradedAt,
                    CreatedAt = DateTime.UtcNow,
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Создание новой оценки
        /// </summary>
        /// <remarks>
        /// Создает новую оценку для отправленного задания.
        /// Оценка может быть создана только для отправки, которая еще не оценена.
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/Grade
        ///     {
        ///       "submissionId": 1,
        ///       "assignmentId": 1,
        ///       "studentId": 3,
        ///       "pointsEarned": 85,
        ///       "maxPoints": 100,
        ///       "feedback": "Хорошая работа, но можно лучше",
        ///       "gradedById": 2
        ///     }
        ///     
        /// </remarks>
        /// <param name="request">Данные для создания оценки</param>
        /// <returns>Созданная оценка</returns>
        /// <response code="201">Оценка успешно создана</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Отправка не найдена</response>
        /// <response code="409">Отправка уже оценена</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPost]
        [ProducesResponseType(typeof(Grade), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Create([FromBody] CreateGradeRequest request)
        {
            try
            {
                var grade = new Grade
                {
                    SubmissionId = request.SubmissionId,
                    AssignmentId = request.AssignmentId,
                    StudentId = request.StudentId,
                    PointsEarned = request.PointsEarned,
                    MaxPoints = request.MaxPoints,
                    Feedback = request.Feedback,
                    GradedBy = request.GradedById,
                    GradedAt = DateTime.UtcNow
                };

                var createdGrade = await _gradeService.Create(grade);
                return CreatedAtAction(nameof(GetById), new { id = createdGrade.Id }, createdGrade);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Обновление оценки
        /// </summary>
        /// <remarks>
        /// Обновляет информацию о существующей оценке (например, изменяет баллы или комментарий)
        /// 
        /// Пример запроса:
        /// 
        ///     PUT /api/Grade/1
        ///     {
        ///       "pointsEarned": 90,
        ///       "maxPoints": 100,
        ///       "feedback": "Отличная работа!"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID оценки</param>
        /// <param name="request">Обновленные данные оценки</param>
        /// <returns>Результат обновления</returns>
        /// <response code="200">Оценка успешно обновлена</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Оценка не найдена</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateGradeRequest request)
        {
            try
            {
                var grade = await _gradeService.GetById(id);

                grade.PointsEarned = request.PointsEarned;
                grade.MaxPoints = request.MaxPoints;
                grade.Feedback = request.Feedback;
                grade.GradedAt = DateTime.UtcNow;

                await _gradeService.Update(grade);
                return Ok(new { message = "Grade updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Удаление оценки
        /// </summary>
        /// <remarks>
        /// Удаляет оценку из системы.
        /// Внимание: это действие необратимо! После удаления оценку нельзя восстановить.
        /// 
        /// Пример запроса:
        /// 
        ///     DELETE /api/Grade/1
        ///     
        /// </remarks>
        /// <param name="id">ID оценки для удаления</param>
        /// <returns>Результат удаления</returns>
        /// <response code="200">Оценка успешно удалена</response>
        /// <response code="404">Оценка не найдена</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _gradeService.Delete(id);
                return Ok(new { message = "Grade deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить оценки студента
        /// </summary>
        /// <remarks>
        /// Возвращает все оценки указанного студента по всем курсам и заданиям
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Grade/student/3
        ///     
        /// </remarks>
        /// <param name="studentId">ID студента</param>
        /// <returns>Список оценок студента</returns>
        /// <response code="200">Успешное получение оценок</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("student/{studentId}")]
        [ProducesResponseType(typeof(List<Grade>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByStudent(int studentId)
        {
            try
            {
                var grades = await _gradeService.GetByStudent(studentId);
                return Ok(grades);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить оценки по заданию
        /// </summary>
        /// <remarks>
        /// Возвращает все оценки для указанного задания
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Grade/assignment/1
        ///     
        /// </remarks>
        /// <param name="assignmentId">ID задания</param>
        /// <returns>Список оценок по заданию</returns>
        /// <response code="200">Успешное получение оценок</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("assignment/{assignmentId}")]
        [ProducesResponseType(typeof(List<Grade>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByAssignment(int assignmentId)
        {
            try
            {
                var grades = await _gradeService.GetByAssignment(assignmentId);
                return Ok(grades);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить оценки по курсу
        /// </summary>
        /// <remarks>
        /// Возвращает все оценки по всем заданиям указанного курса
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Grade/course/1
        ///     
        /// </remarks>
        /// <param name="courseId">ID курса</param>
        /// <returns>Список оценок по курсу</returns>
        /// <response code="200">Успешное получение оценок</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("course/{courseId}")]
        [ProducesResponseType(typeof(List<Grade>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            try
            {
                var grades = await _gradeService.GetByCourse(courseId);
                return Ok(grades);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить средний балл студента
        /// </summary>
        /// <remarks>
        /// Возвращает средний балл указанного студента по всем оцененным заданиям
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Grade/student/3/average
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "average": 87.5
        ///     }
        ///     
        /// </remarks>
        /// <param name="studentId">ID студента</param>
        /// <returns>Средний балл студента</returns>
        /// <response code="200">Успешное получение среднего балла</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("student/{studentId}/average")]
        [ProducesResponseType(typeof(object), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetStudentAverage(int studentId)
        {
            try
            {
                var average = await _gradeService.GetStudentAverage(studentId);
                return Ok(new { average });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить статистику по заданию
        /// </summary>
        /// <remarks>
        /// Возвращает статистическую информацию по оценкам за задание:
        /// средний балл, максимальный балл, минимальный балл, распределение оценок
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Grade/assignment/1/statistics
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "averageGrade": 78.5,
        ///       "highestGrade": 100,
        ///       "lowestGrade": 45,
        ///       "totalGraded": 25,
        ///       "totalUngraded": 5,
        ///       "gradeDistribution": {
        ///         "A (90-100%)": 5,
        ///         "B (80-89%)": 8,
        ///         "C (70-79%)": 7,
        ///         "D (60-69%)": 3,
        ///         "F (<60%)": 2
        ///       }
        ///     }
        ///     
        /// </remarks>
        /// <param name="assignmentId">ID задания</param>
        /// <returns>Статистика оценок по заданию</returns>
        /// <response code="200">Успешное получение статистики</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("assignment/{assignmentId}/statistics")]
        [ProducesResponseType(typeof(GradeStatistics), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetAssignmentStatistics(int assignmentId)
        {
            try
            {
                var stats = await _gradeService.GetAssignmentStatistics(assignmentId);
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Получить оценки студента по курсу
        /// </summary>
        /// <remarks>
        /// Возвращает все оценки указанного студента по конкретному курсу
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/Grade/student/3/course/1
        ///     
        /// </remarks>
        /// <param name="studentId">ID студента</param>
        /// <param name="courseId">ID курса</param>
        /// <returns>Список оценок студента по курсу</returns>
        /// <response code="200">Успешное получение оценок</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("student/{studentId}/course/{courseId}")]
        [ProducesResponseType(typeof(List<Grade>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> GetStudentGradesByCourse(int studentId, int courseId)
        {
            try
            {
                var allGrades = await _gradeService.GetByStudent(studentId);
                var courseGrades = allGrades.Where(g =>
                    _gradeService.GetByCourse(courseId).Result.Any(cg => cg.Id == g.Id));

                return Ok(courseGrades);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}