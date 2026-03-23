using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MoviesAPI.Domain.Entities;

namespace MoviesAPI.Infrastructure.Data.Configurations;

public class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable("People");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(300);
        builder.Property(p => p.Biography).HasMaxLength(10000);
        builder.Property(p => p.PlaceOfBirth).HasMaxLength(500);
        builder.Property(p => p.ProfilePath).HasMaxLength(1000);
        builder.Property(p => p.ImdbId).HasMaxLength(20);
        builder.Property(p => p.KnownForDepartment).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(p => p.Name);
    }
}
