using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}