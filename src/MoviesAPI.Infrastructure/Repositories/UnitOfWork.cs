using Microsoft.EntityFrameworkCore.Storage;
using MoviesAPI.Application.Interfaces;
using MoviesAPI.Application.Interfaces.Repositories;
using MoviesAPI.Infrastructure.Data;

namespace MoviesAPI.Infrastructure.Repositories;

public class UnitOfWork(AppDbContext context, IMovieRepository movies, ITvShowRepository tvShows, IReviewRepository reviews, IUserRepository users) : IUnitOfWork
{
    private IDbContextTransaction? _transaction;

    public IMovieRepository Movies { get; } = movies;
    public ITvShowRepository TvShows { get; } = tvShows;
    public IReviewRepository Reviews { get; } = reviews;
    public IUserRepository Users { get; } = users;

    public IGenericRepository<T> Repository<T>() where T : class => new GenericRepository<T>(context);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default) => await context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default) => _transaction = await context.Database.BeginTransactionAsync(ct);
    public async Task CommitTransactionAsync(CancellationToken ct = default) { if (_transaction is null) throw new InvalidOperationException("No active transaction."); await _transaction.CommitAsync(ct); await _transaction.DisposeAsync(); _transaction = null; }
    public async Task RollbackTransactionAsync(CancellationToken ct = default) { if (_transaction is null) return; await _transaction.RollbackAsync(ct); await _transaction.DisposeAsync(); _transaction = null; }

    public async ValueTask DisposeAsync() { if (_transaction is not null) await _transaction.DisposeAsync(); await context.DisposeAsync(); GC.SuppressFinalize(this); }
}
