using MoviesAPI.Application.Common;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Application.Interfaces.Repositories;

public interface IReviewRepository : IGenericRepository<Review>
{
    Task<PagedResult<Review>> GetPagedReviewsAsync(MediaType mediaType, int mediaId, PaginationParams pagination, CancellationToken ct = default);
    Task<Review?> GetReviewWithUserAsync(int reviewId, CancellationToken ct = default);
    Task<bool> UserHasReviewedAsync(int userId, MediaType mediaType, int mediaId, CancellationToken ct = default);
}
