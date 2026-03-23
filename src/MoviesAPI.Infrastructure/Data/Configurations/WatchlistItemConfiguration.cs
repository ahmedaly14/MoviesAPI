using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class WatchlistItemConfiguration : IEntityTypeConfiguration<WatchlistItem>
{
    public void Configure(EntityTypeBuilder<WatchlistItem> builder)
    {
        builder.ToTable("WatchlistItems");
        builder.HasKey(wi => new { wi.WatchlistId, wi.MediaType, wi.MediaId });
        builder.Property(wi => wi.MediaType).HasConversion<string>().HasMaxLength(20);
        builder.Property(wi => wi.Notes).HasMaxLength(1000);
    }
}
