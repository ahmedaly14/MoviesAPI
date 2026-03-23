using Microsoft.EntityFrameworkCore;
using MoviesAPI.Application.Common;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;
using MoviesAPI.Infrastructure.Data;

namespace MoviesAPI.Infrastructure.Repositories;

public class ReviewRepository(AppDbContext context) : GenericRepository<Review>(context), IReviewRepository
{
    public async Task<PagedResult<Review>> GetPagedReviewsAsync(MediaType mediaType, int mediaId, PaginationParams pagination, CancellationToken ct = default)
    {
        var query = Context.Reviews.AsNoTracking().Include(r => r.User)
            .Where(r => r.MediaType == mediaType && r.MediaId == mediaId)
            .OrderByDescending(r => r.CreatedAt);

        var total = await query.CountAsync(ct);
        var items = await query.Skip((pagination.PageNumber - 1) * pagination.PageSize).Take(pagination.PageSize).ToListAsync(ct);
        return PagedResult<Review>.Create(items, total, pagination.PageNumber, pagination.PageSize);
    }

    public async Task<Review?> GetReviewWithUserAsync(int reviewId, CancellationToken ct = default)
        => await Context.Reviews.AsNoTracking().Include(r => r.User).FirstOrDefaultAsync(r => r.Id == reviewId, ct);

    public async Task<bool> UserHasReviewedAsync(int userId, MediaType mediaType, int mediaId, CancellationToken ct = default)
        => await Context.Reviews.AnyAsync(r => r.UserId == userId && r.MediaType == mediaType && r.MediaId == mediaId, ct);
}
