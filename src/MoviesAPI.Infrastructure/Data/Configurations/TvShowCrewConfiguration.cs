using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class TvShowCrewConfiguration : IEntityTypeConfiguration<TvShowCrew>
{
    public void Configure(EntityTypeBuilder<TvShowCrew> builder)
    {
        builder.ToTable("TvShowCrew");
        builder.HasKey(tc => new { tc.TvShowId, tc.PersonId, tc.Job });
        builder.Property(tc => tc.Department).IsRequired().HasMaxLength(100);
        builder.Property(tc => tc.Job).IsRequired().HasMaxLength(100);
        builder.HasOne(tc => tc.TvShow).WithMany(t => t.Crew).HasForeignKey(tc => tc.TvShowId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(tc => tc.Person).WithMany(p => p.TvShowCrewRoles).HasForeignKey(tc => tc.PersonId).OnDelete(DeleteBehavior.Cascade);
    }
}
