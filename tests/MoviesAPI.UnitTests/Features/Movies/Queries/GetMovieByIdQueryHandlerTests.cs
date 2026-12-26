using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using FluentAssertions;
using Moq;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Features.Movies.Mappings;
using MoviesAPI.Application.Features.Movies.Queries.GetMovieById;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Application.Mappings;
using MoviesAPI.Domain.Entities;
using Xunit;

namespace MoviesAPI.UnitTests.Features.Movies.Queries;

public class GetMovieByIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IMovieRepository> _movieRepoMock = new();
    private readonly IMapper _mapper;

    public GetMovieByIdQueryHandlerTests()
    {
        var config = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(MovieMappingProfile).Assembly),
            NullLoggerFactory.Instance);
        _mapper = config.CreateMapper();
        _uowMock.Setup(u => u.Movies).Returns(_movieRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ExistingMovie_ReturnsSuccess()
    {
        var movie = new Movie
        {
            Id = 1, Title = "Inception",
            Genres = [], Cast = [], Crew = [],
            CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };

        _movieRepoMock
            .Setup(r => r.GetMovieDetailAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(movie);

        var handler = new GetMovieByIdQueryHandler(_uowMock.Object, _mapper);
        var result  = await handler.Handle(new GetMovieByIdQuery(1), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Title.Should().Be("Inception");
    }

    [Fact]
    public async Task Handle_NonExistingMovie_ReturnsNotFound()
    {
        _movieRepoMock
            .Setup(r => r.GetMovieDetailAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie?)null);

        var handler = new GetMovieByIdQueryHandler(_uowMock.Object, _mapper);
        var result  = await handler.Handle(new GetMovieByIdQuery(99), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.StatusCode.Should().Be(404);
    }
}
