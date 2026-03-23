using MoviesAPI.Application.Interfaces.Services;

namespace MoviesAPI.Infrastructure.Services;

public class PasswordService : IPasswordService
{
    public string Hash(string plainPassword)
        => BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 12);

    public bool Verify(string plainPassword, string hashedPassword)
        => BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
}
