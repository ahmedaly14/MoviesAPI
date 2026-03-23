using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class MovieCrewConfiguration : IEntityTypeConfiguration<MovieCrew>
{
    public void Configure(EntityTypeBuilder<MovieCrew> builder)
    {
        builder.ToTable("MovieCrew");
        builder.HasKey(mc => new { mc.MovieId, mc.PersonId, mc.Job });
        builder.Property(mc => mc.Department).IsRequired().HasMaxLength(100);
        builder.Property(mc => mc.Job).IsRequired().HasMaxLength(100);
        builder.HasOne(mc => mc.Movie).WithMany(m => m.Crew).HasForeignKey(mc => mc.MovieId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(mc => mc.Person).WithMany(p => p.MovieCrewRoles).HasForeignKey(mc => mc.PersonId).OnDelete(DeleteBehavior.Cascade);
    }
}
