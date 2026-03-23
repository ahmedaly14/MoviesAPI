using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class TvShowCastConfiguration : IEntityTypeConfiguration<TvShowCast>
{
    public void Configure(EntityTypeBuilder<TvShowCast> builder)
    {
        builder.ToTable("TvShowCast");
        builder.HasKey(tc => new { tc.TvShowId, tc.PersonId });
        builder.Property(tc => tc.Character).HasMaxLength(500);
        builder.HasOne(tc => tc.TvShow).WithMany(t => t.Cast).HasForeignKey(tc => tc.TvShowId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(tc => tc.Person).WithMany(p => p.TvShowRoles).HasForeignKey(tc => tc.PersonId).OnDelete(DeleteBehavior.Cascade);
    }
}
