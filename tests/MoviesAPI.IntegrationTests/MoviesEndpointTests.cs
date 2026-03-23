using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net;
using Xunit;

namespace MoviesAPI.IntegrationTests;

public class MoviesEndpointTests(CustomWebApplicationFactory<Program> factory)
    : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetMovies_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/movies");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetMovieTrending_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/movies/trending");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetMovie_NonExisting_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/movies/99999");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateMovie_WithoutAuth_ReturnsUnauthorized()
    {
        var content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");
        var response = await _client.PostAsync("/api/movies", content);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetGenres_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/genres");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
