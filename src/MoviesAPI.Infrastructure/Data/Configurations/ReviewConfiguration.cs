using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Title).IsRequired().HasMaxLength(200);
        builder.Property(r => r.Body).IsRequired().HasMaxLength(10000);
        builder.Property(r => r.MediaType).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(r => new { r.UserId, r.MediaType, r.MediaId }).IsUnique();
        builder.HasIndex(r => r.IsDeleted);
        builder.HasOne(r => r.Movie).WithMany(m => m.Reviews).HasForeignKey(r => r.MovieId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(r => r.TvShow).WithMany(t => t.Reviews).HasForeignKey(r => r.TvShowId).OnDelete(DeleteBehavior.NoAction);
    }
}
