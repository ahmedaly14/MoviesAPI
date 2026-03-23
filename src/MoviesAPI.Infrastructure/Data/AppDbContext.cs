using Microsoft.EntityFrameworkCore;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Infrastructure.Data.Interceptors;

namespace MoviesAPI.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options, AuditableEntityInterceptor auditInterceptor)
    : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<TvShow> TvShows => Set<TvShow>();
    public DbSet<Season> Seasons => Set<Season>();
    public DbSet<Episode> Episodes => Set<Episode>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<MovieCast> MovieCast => Set<MovieCast>();
    public DbSet<MovieCrew> MovieCrew => Set<MovieCrew>();
    public DbSet<TvShowCast> TvShowCast => Set<TvShowCast>();
    public DbSet<TvShowCrew> TvShowCrew => Set<TvShowCrew>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRefreshToken> RefreshTokens => Set<UserRefreshToken>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Watchlist> Watchlists => Set<Watchlist>();
    public DbSet<WatchlistItem> WatchlistItems => Set<WatchlistItem>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<WatchHistory> WatchHistory => Set<WatchHistory>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(auditInterceptor);
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Global soft-delete query filters
        modelBuilder.Entity<Movie>().HasQueryFilter(m => !m.IsDeleted);
        modelBuilder.Entity<TvShow>().HasQueryFilter(t => !t.IsDeleted);
        modelBuilder.Entity<Review>().HasQueryFilter(r => !r.IsDeleted);

        SeedStaticData(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    // Only static reference data is seeded here (no BCrypt calls).
    // Users are seeded by DbSeeder at runtime so IPasswordService can hash properly.
    private static void SeedStaticData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Language>().HasData(
            new Language { Id = 1, Code = "en", EnglishName = "English",  NativeName = "English"  },
            new Language { Id = 2, Code = "es", EnglishName = "Spanish",  NativeName = "Español"  },
            new Language { Id = 3, Code = "fr", EnglishName = "French",   NativeName = "Français" },
            new Language { Id = 4, Code = "de", EnglishName = "German",   NativeName = "Deutsch"  },
            new Language { Id = 5, Code = "ja", EnglishName = "Japanese", NativeName = "日本語"     },
            new Language { Id = 6, Code = "ko", EnglishName = "Korean",   NativeName = "한국어"     }
        );

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1,  Name = "Action",          Slug = "action"      },
            new Genre { Id = 2,  Name = "Comedy",          Slug = "comedy"      },
            new Genre { Id = 3,  Name = "Drama",           Slug = "drama"       },
            new Genre { Id = 4,  Name = "Horror",          Slug = "horror"      },
            new Genre { Id = 5,  Name = "Science Fiction", Slug = "sci-fi"      },
            new Genre { Id = 6,  Name = "Thriller",        Slug = "thriller"    },
            new Genre { Id = 7,  Name = "Romance",         Slug = "romance"     },
            new Genre { Id = 8,  Name = "Animation",       Slug = "animation"   },
            new Genre { Id = 9,  Name = "Documentary",     Slug = "documentary" },
            new Genre { Id = 10, Name = "Fantasy",         Slug = "fantasy"     }
        );
    }
}
