using server.Modules.Users.DTOs;
using server.Modules.Users.Models;

namespace server.Modules.Users.Services;

public interface IUserService
{
    Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
    Task<User> UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
