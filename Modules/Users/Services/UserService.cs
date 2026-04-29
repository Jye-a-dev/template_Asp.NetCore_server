using server.Common.Exceptions;
using server.Common.Helpers;
using server.Modules.Users.DTOs;
using server.Modules.Users.Models;
using server.Modules.Users.Repositories;

namespace server.Modules.Users.Services;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
        => _userRepository.GetAllAsync(cancellationToken);

    public async Task<User> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await _userRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("User not found.");

    public Task<User> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant()
        };

        return _userRepository.CreateAsync(user, cancellationToken);
    }

    public async Task<User> UpdateAsync(Guid id, UpdateUserDto dto, CancellationToken cancellationToken = default)
    {
        var user = await GetByIdAsync(id, cancellationToken);

        user.FullName = dto.FullName.Trim();
        user.Email = dto.Email.Trim().ToLowerInvariant();
        user.UpdatedAt = DateTimeHelper.UtcNow();

        await _userRepository.UpdateAsync(user, cancellationToken);
        return user;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetByIdAsync(id, cancellationToken);
        await _userRepository.DeleteAsync(user, cancellationToken);
    }
}
