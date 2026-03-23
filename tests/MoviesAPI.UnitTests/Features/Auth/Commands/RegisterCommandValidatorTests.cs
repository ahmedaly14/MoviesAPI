using FluentValidation.TestHelper;
using MoviesAPI.Application.Features.Auth.Commands.Register;
using Xunit;

namespace MoviesAPI.UnitTests.Features.Auth.Commands;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    private static RegisterCommand Valid() => new("johndoe", "john@example.com", "P@ssword1!", "John Doe");

    [Fact]
    public void Validate_ValidCommand_Passes()
        => _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();

    [Theory]
    [InlineData("jo")]          // too short
    [InlineData("john doe")]    // space
    [InlineData("")]            // empty
    public void Validate_InvalidUsername_Fails(string username)
        => _validator.TestValidate(Valid() with { Username = username }).ShouldHaveValidationErrorFor(x => x.Username);

    [Theory]
    [InlineData("notanemail")]
    [InlineData("")]
    public void Validate_InvalidEmail_Fails(string email)
        => _validator.TestValidate(Valid() with { Email = email }).ShouldHaveValidationErrorFor(x => x.Email);

    [Theory]
    [InlineData("short")]       // too short
    [InlineData("alllowercase1!")]  // no uppercase
    [InlineData("ALLUPPERCASE1!")]  // no lowercase
    [InlineData("NoSpecialChar1")]  // no special char
    public void Validate_WeakPassword_Fails(string password)
        => _validator.TestValidate(Valid() with { Password = password }).ShouldHaveValidationErrorFor(x => x.Password);
}
