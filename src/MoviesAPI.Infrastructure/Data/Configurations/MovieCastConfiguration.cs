using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class MovieCastConfiguration : IEntityTypeConfiguration<MovieCast>
{
    public void Configure(EntityTypeBuilder<MovieCast> builder)
    {
        builder.ToTable("MovieCast");
        builder.HasKey(mc => new { mc.MovieId, mc.PersonId });
        builder.Property(mc => mc.Character).HasMaxLength(500);
        builder.HasOne(mc => mc.Movie).WithMany(m => m.Cast).HasForeignKey(mc => mc.MovieId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(mc => mc.Person).WithMany(p => p.MovieRoles).HasForeignKey(mc => mc.PersonId).OnDelete(DeleteBehavior.Cascade);
    }
}
