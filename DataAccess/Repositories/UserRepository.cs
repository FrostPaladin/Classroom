using Microsoft.EntityFrameworkCore;
using Domain.Interfaces;
using Domain.Models;
using System.Linq.Expressions;

namespace DataAccess.Repositories
{
    public class UserRepository : RepositoryBase<User>, IUserRepository
    {
        public UserRepository(ClasroomContext repositoryContext) : base(repositoryContext)
        {
        }

        public async Task<User?> GetByEmail(string email)
        {
            var users = await FindByCondition(u => u.Email == email);
            return users.FirstOrDefault();
        }

        public async Task<List<User>> GetUsersByRole(string role)
        {
            return await FindByCondition(u => u.Role == role);
        }

        public async Task<bool> UserExists(string email)
        {
            return await RepositoryContext.Users
                .AnyAsync(u => u.Email == email);
        }
    }
}