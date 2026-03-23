using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.ToTable("Movies");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Title).IsRequired().HasMaxLength(500);
        builder.Property(m => m.OriginalTitle).HasMaxLength(500);
        builder.Property(m => m.Overview).HasMaxLength(5000);
        builder.Property(m => m.Tagline).HasMaxLength(500);
        builder.Property(m => m.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(m => m.Budget).HasColumnType("decimal(18,2)");
        builder.Property(m => m.Revenue).HasColumnType("decimal(18,2)");
        builder.Property(m => m.PosterUrl).HasMaxLength(1000);
        builder.Property(m => m.BackdropUrl).HasMaxLength(1000);
        builder.Property(m => m.TrailerUrl).HasMaxLength(1000);
        builder.Property(m => m.ImdbId).HasMaxLength(20);

        builder.HasIndex(m => m.ImdbId).IsUnique().HasFilter("[ImdbId] IS NOT NULL");
        builder.HasIndex(m => m.TmdbId).IsUnique().HasFilter("[TmdbId] IS NOT NULL");
        builder.HasIndex(m => m.Title);
        builder.HasIndex(m => m.Popularity);
        builder.HasIndex(m => m.IsDeleted);

        builder.HasOne(m => m.Language).WithMany(l => l.Movies).HasForeignKey(m => m.LanguageId).OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(m => m.Genres).WithMany(g => g.Movies)
            .UsingEntity("MovieGenres",
                l => l.HasOne(typeof(Genre)).WithMany().HasForeignKey("GenreId"),
                r => r.HasOne(typeof(Movie)).WithMany().HasForeignKey("MovieId"));

        builder.HasMany(m => m.Reviews).WithOne(r => r.Movie).HasForeignKey(r => r.MovieId).OnDelete(DeleteBehavior.SetNull);
    }
}
