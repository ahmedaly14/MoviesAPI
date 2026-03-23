namespace MoviesAPI.Application.Interfaces.Services;

/// <summary>
/// Abstracts password hashing so the Application layer never depends on BCrypt directly.
/// </summary>
public interface IPasswordService
{
    string Hash(string plainPassword);
    bool Verify(string plainPassword, string hashedPassword);
}
