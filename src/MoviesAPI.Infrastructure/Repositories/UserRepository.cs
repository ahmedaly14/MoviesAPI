using Microsoft.EntityFrameworkCore;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Infrastructure.Data;

namespace MoviesAPI.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : GenericRepository<User>(context), IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await Context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default)
        => await Context.Users.FirstOrDefaultAsync(u => u.Username == username, ct);

    public async Task<User?> GetUserWithRefreshTokensAsync(int userId, CancellationToken ct = default)
        => await Context.Users
            .Include(u => u.RefreshTokens)
            .FirstOrDefaultAsync(u => u.Id == userId, ct);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => await Context.Users.AnyAsync(u => u.Email == email, ct);

    public async Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default)
        => await Context.Users.AnyAsync(u => u.Username == username, ct);
}
