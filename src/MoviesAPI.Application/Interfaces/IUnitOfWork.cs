using MoviesAPI.Application.Interfaces.Repositories;

namespace MoviesAPI.Application.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IMovieRepository Movies { get; }
    ITvShowRepository TvShows { get; }
    IReviewRepository Reviews { get; }
    IUserRepository Users { get; }
    IGenericRepository<T> Repository<T>() where T : class;

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
