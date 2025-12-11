using Domain.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Classroom.Contracts.User;
using System.ComponentModel.DataAnnotations;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Получить всех пользователей
        /// </summary>
        /// <remarks>
        /// Возвращает список всех пользователей системы
        /// 
        /// Пример ответа:
        /// 
        ///     GET /api/User
        ///     [
        ///       {
        ///         "id": 1,
        ///         "email": "student@example.com",
        ///         "firstName": "Иван",
        ///         "lastName": "Иванов",
        ///         "role": "student",
        ///         "avatarUrl": null,
        ///         "isActive": true,
        ///         "createdAt": "2024-01-15T10:30:00Z"
        ///       }
        ///     ]
        ///     
        /// </remarks>
        /// <returns>Список пользователей</returns>
        /// <response code="200">Успешное получение списка пользователей</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet]
        [ProducesResponseType(typeof(List<GetUserResponse>), 200)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _userService.GetAll();
                var response = users.Select(u => new GetUserResponse()
                {
                    Id = u.Id,
                    Email = u.Email,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Role = u.Role,
                    AvatarUrl = u.AvatarUrl,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt ?? DateTime.MinValue
                });
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Получить пользователя по ID
        /// </summary>
        /// <remarks>
        /// Возвращает информацию о конкретном пользователе
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/User/1
        ///     
        /// Пример ответа:
        /// 
        ///     {
        ///       "id": 1,
        ///       "email": "student@example.com",
        ///       "firstName": "Иван",
        ///       "lastName": "Иванов",
        ///       "role": "student",
        ///       "avatarUrl": null,
        ///       "isActive": true,
        ///       "createdAt": "2024-01-15T10:30:00Z"
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID пользователя</param>
        /// <returns>Информация о пользователе</returns>
        /// <response code="200">Пользователь найден</response>
        /// <response code="404">Пользователь не найден</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(GetUserResponse), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _userService.GetById(id);
                var response = new GetUserResponse()
                {
                    Id = result.Id,
                    Email = result.Email,
                    FirstName = result.FirstName,
                    LastName = result.LastName,
                    Role = result.Role,
                    AvatarUrl = result.AvatarUrl,
                    IsActive = result.IsActive,
                    CreatedAt = result.CreatedAt ?? DateTime.MinValue
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"User with id {id} not found" });

                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Создание нового пользователя
        /// </summary>
        /// <remarks>
        /// Создает нового пользователя в системе. Роль может быть: student, teacher, admin
        /// 
        /// Пример запроса:
        /// 
        ///     POST /api/User
        ///     {
        ///       "email": "newuser@example.com",
        ///       "password": "SecurePassword123!",
        ///       "firstName": "Иван",
        ///       "lastName": "Иванов",
        ///       "role": "student",
        ///       "avatarUrl": "https://example.com/avatar.jpg"
        ///     }
        ///     
        /// </remarks>
        /// <param name="request">Данные для создания пользователя</param>
        /// <returns>Результат создания</returns>
        /// <response code="200">Пользователь успешно создан</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="409">Пользователь с таким email уже существует</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(409)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Add([FromBody] CreateUserRequest request)
        {
            try
            {
                // Валидация данных
                if (string.IsNullOrEmpty(request.Email) || !request.Email.Contains("@"))
                    return BadRequest(new { message = "Invalid email address" });

                if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 6)
                    return BadRequest(new { message = "Password must be at least 6 characters long" });

                if (string.IsNullOrEmpty(request.FirstName) || string.IsNullOrEmpty(request.LastName))
                    return BadRequest(new { message = "First name and last name are required" });

                var userDto = new User()
                {
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password), // Хеширование пароля
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Role = request.Role,
                    AvatarUrl = request.AvatarUrl,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                await _userService.Create(userDto);

                return Ok(new
                {
                    message = "User created successfully",
                    userId = userDto.Id,
                    email = userDto.Email
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("already exists"))
                    return Conflict(new { message = ex.Message });

                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Обновление данных пользователя
        /// </summary>
        /// <remarks>
        /// Обновляет информацию о существующем пользователе
        /// 
        /// Пример запроса:
        /// 
        ///     PUT /api/User/1
        ///     {
        ///       "id": 1,
        ///       "email": "updated@example.com",
        ///       "firstName": "Петр",
        ///       "lastName": "Петров",
        ///       "role": "teacher",
        ///       "avatarUrl": "https://example.com/new-avatar.jpg",
        ///       "isActive": true
        ///     }
        ///     
        /// </remarks>
        /// <param name="id">ID пользователя</param>
        /// <param name="request">Обновленные данные пользователя</param>
        /// <returns>Результат обновления</returns>
        /// <response code="200">Пользователь успешно обновлен</response>
        /// <response code="400">Некорректные данные</response>
        /// <response code="404">Пользователь не найден</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpPut("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
        {
            try
            {
                var existingUser = await _userService.GetById(id);

                // Обновляем только разрешенные поля
                existingUser.FirstName = request.FirstName ?? existingUser.FirstName;
                existingUser.LastName = request.LastName ?? existingUser.LastName;
                existingUser.Role = request.Role ?? existingUser.Role;
                existingUser.AvatarUrl = request.AvatarUrl ?? existingUser.AvatarUrl;
                existingUser.IsActive = request.IsActive ?? existingUser.IsActive;
                existingUser.UpdatedAt = DateTime.UtcNow;

                // Если предоставлен новый пароль, хешируем его
                if (!string.IsNullOrEmpty(request.Password))
                {
                    existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
                }

                await _userService.Update(existingUser);

                return Ok(new
                {
                    message = "User updated successfully",
                    userId = existingUser.Id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"User with id {id} not found" });

                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Удаление пользователя
        /// </summary>
        /// <remarks>
        /// Удаляет пользователя из системы. 
        /// Внимание: это действие необратимо!
        /// 
        /// Пример запроса:
        /// 
        ///     DELETE /api/User/1
        ///     
        /// </remarks>
        /// <param name="id">ID пользователя для удаления</param>
        /// <returns>Результат удаления</returns>
        /// <response code="200">Пользователь успешно удален</response>
        /// <response code="404">Пользователь не найден</response>
        /// <response code="500">Ошибка сервера</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _userService.Delete(id);

                return Ok(new
                {
                    message = "User deleted successfully",
                    userId = id
                });
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not found"))
                    return NotFound(new { message = $"User with id {id} not found" });

                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Поиск пользователей по email
        /// </summary>
        /// <remarks>
        /// Ищет пользователей по части email адреса
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/User/search/example.com
        ///     
        /// </remarks>
        /// <param name="email">Часть email для поиска</param>
        /// <returns>Список найденных пользователей</returns>
        /// <response code="200">Успешный поиск</response>
        /// <response code="400">Некорректный запрос</response>
        [HttpGet("search/{email}")]
        [ProducesResponseType(typeof(List<GetUserResponse>), 200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> SearchByEmail(string email)
        {
            try
            {
                if (string.IsNullOrEmpty(email) || email.Length < 3)
                    return BadRequest(new { message = "Search term must be at least 3 characters long" });

                var allUsers = await _userService.GetAll();
                var filteredUsers = allUsers
                    .Where(u => u.Email.Contains(email, StringComparison.OrdinalIgnoreCase))
                    .Select(u => new GetUserResponse()
                    {
                        Id = u.Id,
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Role = u.Role,
                        AvatarUrl = u.AvatarUrl,
                        IsActive = u.IsActive,
                        CreatedAt = u.CreatedAt ?? DateTime.MinValue
                    })
                    .ToList();

                return Ok(filteredUsers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        /// <summary>
        /// Получить пользователей по роли
        /// </summary>
        /// <remarks>
        /// Возвращает всех пользователей с указанной ролью (student, teacher, admin)
        /// 
        /// Пример запроса:
        /// 
        ///     GET /api/User/role/student
        ///     
        /// </remarks>
        /// <param name="role">Роль пользователей</param>
        /// <returns>Список пользователей с указанной ролью</returns>
        [HttpGet("role/{role}")]
        [ProducesResponseType(typeof(List<GetUserResponse>), 200)]
        public async Task<IActionResult> GetByRole(string role)
        {
            try
            {
                var allUsers = await _userService.GetAll();
                var filteredUsers = allUsers
                    .Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase))
                    .Select(u => new GetUserResponse()
                    {
                        Id = u.Id,
                        Email = u.Email,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Role = u.Role,
                        AvatarUrl = u.AvatarUrl,
                        IsActive = u.IsActive,
                        CreatedAt = u.CreatedAt ?? DateTime.MinValue
                    })
                    .ToList();

                return Ok(filteredUsers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }
    }
}