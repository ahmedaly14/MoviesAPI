using FluentAssertions;
using FluentValidation.TestHelper;
using MoviesAPI.Application.Features.Movies.Commands.CreateMovie;
using MoviesAPI.Domain.Enums;
using Xunit;

namespace MoviesAPI.UnitTests.Features.Movies.Commands;

public class CreateMovieCommandValidatorTests
{
    private readonly CreateMovieCommandValidator _validator = new();

    private static CreateMovieCommand Valid() => new(
        Title: "Inception", OriginalTitle: null,
        Overview: "A mind-bending thriller.", Tagline: null,
        ReleaseDate: new DateOnly(2010, 7, 16), Runtime: 148,
        Budget: 160_000_000, Revenue: 836_000_000,
        Status: MovieStatus.Released, PosterUrl: null, BackdropUrl: null,
        TrailerUrl: null, ImdbId: "tt1375666", TmdbId: 27205,
        IsAdult: false, LanguageId: 1, GenreIds: [1, 5]);

    [Fact]
    public void Validate_ValidCommand_Passes()
        => _validator.TestValidate(Valid()).ShouldNotHaveAnyValidationErrors();

    [Fact]
    public void Validate_EmptyTitle_Fails()
        => _validator.TestValidate(Valid() with { Title = "" }).ShouldHaveValidationErrorFor(x => x.Title);

    [Theory]
    [InlineData("tt123")]
    [InlineData("nm0000228")]
    [InlineData("1375666")]
    public void Validate_InvalidImdbId_Fails(string imdbId)
        => _validator.TestValidate(Valid() with { ImdbId = imdbId }).ShouldHaveValidationErrorFor(x => x.ImdbId);

    [Fact]
    public void Validate_NegativeRuntime_Fails()
        => _validator.TestValidate(Valid() with { Runtime = -5 }).ShouldHaveValidationErrorFor(x => x.Runtime);
}
