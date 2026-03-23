using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class TvShowConfiguration : IEntityTypeConfiguration<TvShow>
{
    public void Configure(EntityTypeBuilder<TvShow> builder)
    {
        builder.ToTable("TvShows");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).IsRequired().HasMaxLength(500);
        builder.Property(t => t.OriginalName).HasMaxLength(500);
        builder.Property(t => t.Overview).HasMaxLength(5000);
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(t => t.Type).HasConversion<string>().HasMaxLength(50);
        builder.Property(t => t.PosterUrl).HasMaxLength(1000);
        builder.Property(t => t.BackdropUrl).HasMaxLength(1000);
        builder.HasIndex(t => t.Name);
        builder.HasIndex(t => t.IsDeleted);

        builder.HasOne(t => t.Language).WithMany(l => l.TvShows).HasForeignKey(t => t.LanguageId).OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(t => t.Genres).WithMany(g => g.TvShows)
            .UsingEntity("TvShowGenres",
                l => l.HasOne(typeof(Genre)).WithMany().HasForeignKey("GenreId"),
                r => r.HasOne(typeof(TvShow)).WithMany().HasForeignKey("TvShowId"));

        builder.HasMany(t => t.Seasons).WithOne(s => s.TvShow).HasForeignKey(s => s.TvShowId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(t => t.Reviews).WithOne(r => r.TvShow).HasForeignKey(r => r.TvShowId).OnDelete(DeleteBehavior.SetNull);
    }
}
