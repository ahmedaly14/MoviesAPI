using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MoviesAPI.Application.Interfaces.Services;
using MoviesAPI.Domain.Entities;
using MoviesAPI.Domain.Enums;

namespace MoviesAPI.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope   = services.CreateScope();
        var db       = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var password = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        var logger   = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();

        // Integration tests run on the EF in-memory provider and create their own schema.
        if ((db.Database.ProviderName ?? string.Empty).Contains("InMemory", StringComparison.OrdinalIgnoreCase))
            return;

        await EnsureSchemaAsync(db, logger);
        await SeedUsersAsync(db, password, logger);
        await SeedCatalogAsync(db, logger);
    }

    private static async Task EnsureSchemaAsync(AppDbContext db, ILogger logger)
    {
        if (db.Database.IsSqlite())
        {
            // The migrations in this repo are SQL Server migrations. Demo deployments
            // run on SQLite (Database:Provider=Sqlite), so the schema is built from the
            // model instead of from those migrations.
            await db.Database.EnsureCreatedAsync();
            logger.LogInformation("SQLite schema ready");
            return;
        }

        await db.Database.MigrateAsync();
    }

    private static async Task SeedUsersAsync(AppDbContext db, IPasswordService password, ILogger logger)
    {
        if (!await db.Users.AnyAsync(u => u.Username == "admin"))
        {
            db.Users.Add(new User
            {
                Username        = "admin",
                Email           = "admin@moviesapi.com",
                PasswordHash    = password.Hash("Admin@123"),
                FullName        = "System Admin",
                Role            = UserRole.Admin,
                IsEmailVerified = true,
                CreatedAt       = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
            logger.LogInformation("Seeded admin user");
        }

        if (!await db.Users.AnyAsync(u => u.Username == "johndoe"))
        {
            db.Users.Add(new User
            {
                Username        = "johndoe",
                Email           = "john@example.com",
                PasswordHash    = password.Hash("User@123"),
                FullName        = "John Doe",
                Role            = UserRole.User,
                IsEmailVerified = true,
                CreatedAt       = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
            logger.LogInformation("Seeded regular user");
        }

        await db.SaveChangesAsync();
    }

    /// <summary>
    /// A small sample catalog so the demo instance has something to show. Only runs on an
    /// empty database; it never touches data that is already there.
    /// </summary>
    private static async Task SeedCatalogAsync(AppDbContext db, ILogger logger)
    {
        if (await db.Movies.AnyAsync() || await db.TvShows.AnyAsync())
            return;

        var genres  = await db.Genres.ToDictionaryAsync(g => g.Slug);
        var english = await db.Languages.FirstOrDefaultAsync(l => l.Code == "en");
        var japanese = await db.Languages.FirstOrDefaultAsync(l => l.Code == "ja");
        var korean  = await db.Languages.FirstOrDefaultAsync(l => l.Code == "ko");

        // ── People ────────────────────────────────────────────────────────
        var nolan = NewPerson("Christopher Nolan", KnownForDepartment.Directing, "London, England",
            new DateOnly(1970, 7, 30), 68.4, "Director and writer known for large-format filmmaking and non-linear structure.");
        var villeneuve = NewPerson("Denis Villeneuve", KnownForDepartment.Directing, "Trois-Rivières, Quebec, Canada",
            new DateOnly(1967, 10, 3), 61.7, "Canadian director known for science fiction and tense character studies.");
        var bong = NewPerson("Bong Joon-ho", KnownForDepartment.Directing, "Daegu, South Korea",
            new DateOnly(1969, 9, 14), 44.2, "South Korean director and writer working across genre and satire.");
        var miyazaki = NewPerson("Hayao Miyazaki", KnownForDepartment.Directing, "Tokyo, Japan",
            new DateOnly(1941, 1, 5), 52.9, "Co-founder of Studio Ghibli and director of animated features.");
        var miller = NewPerson("George Miller", KnownForDepartment.Directing, "Brisbane, Queensland, Australia",
            new DateOnly(1945, 3, 3), 33.1, "Australian director and producer.");
        var daniels = NewPerson("Daniel Kwan", KnownForDepartment.Directing, "Westborough, Massachusetts, USA",
            new DateOnly(1988, 2, 10), 21.6, "Half of the directing duo Daniels.");

        var leo = NewPerson("Leonardo DiCaprio", KnownForDepartment.Acting, "Los Angeles, California, USA",
            new DateOnly(1974, 11, 11), 70.2, "Actor and producer.");
        var bale = NewPerson("Christian Bale", KnownForDepartment.Acting, "Haverfordwest, Wales",
            new DateOnly(1974, 1, 30), 63.8, "Actor known for physical transformations across genres.");
        var ledger = NewPerson("Heath Ledger", KnownForDepartment.Acting, "Perth, Western Australia, Australia",
            new DateOnly(1979, 4, 4), 58.3, "Australian actor. Died in 2008.");
        var mcconaughey = NewPerson("Matthew McConaughey", KnownForDepartment.Acting, "Uvalde, Texas, USA",
            new DateOnly(1969, 11, 4), 57.6, "Actor and producer.");
        var chalamet = NewPerson("Timothée Chalamet", KnownForDepartment.Acting, "New York City, New York, USA",
            new DateOnly(1995, 12, 27), 74.1, "Actor working in independent and large-scale film.");
        var zendaya = NewPerson("Zendaya", KnownForDepartment.Acting, "Oakland, California, USA",
            new DateOnly(1996, 9, 1), 76.5, "Actor and singer.");
        var song = NewPerson("Song Kang-ho", KnownForDepartment.Acting, "Gimhae, South Korea",
            new DateOnly(1967, 1, 17), 41.8, "South Korean actor and frequent collaborator of Bong Joon-ho.");
        var theron = NewPerson("Charlize Theron", KnownForDepartment.Acting, "Benoni, South Africa",
            new DateOnly(1975, 8, 7), 55.4, "Actor and producer.");
        var yeoh = NewPerson("Michelle Yeoh", KnownForDepartment.Acting, "Ipoh, Malaysia",
            new DateOnly(1962, 8, 6), 49.7, "Actor known for martial arts and drama roles.");

        db.People.AddRange(nolan, villeneuve, bong, miyazaki, miller, daniels,
                           leo, bale, ledger, mcconaughey, chalamet, zendaya, song, theron, yeoh);

        // ── Movies ────────────────────────────────────────────────────────
        var inception = new Movie
        {
            Title = "Inception",
            Overview = "A thief who steals corporate secrets through dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.",
            Tagline = "Your mind is the scene of the crime.",
            ReleaseDate = new DateOnly(2010, 7, 16),
            Runtime = 148,
            Status = MovieStatus.Released,
            LanguageId = english?.Id,
            VoteAverage = 8.4,
            VoteCount = 37_120,
            Popularity = 91.4,
            Genres = [genres["sci-fi"], genres["action"], genres["thriller"]],
            Cast =
            [
                new MovieCast { Person = leo, Character = "Dom Cobb", CastOrder = 1 }
            ]
        };

        var darkKnight = new Movie
        {
            Title = "The Dark Knight",
            Overview = "Batman raises the stakes in his war on crime when a criminal mastermind known as the Joker begins a campaign of chaos in Gotham.",
            Tagline = "Why so serious?",
            ReleaseDate = new DateOnly(2008, 7, 18),
            Runtime = 152,
            Status = MovieStatus.Released,
            LanguageId = english?.Id,
            VoteAverage = 9.0,
            VoteCount = 68_540,
            Popularity = 88.1,
            Genres = [genres["action"], genres["drama"], genres["thriller"]],
            Cast =
            [
                new MovieCast { Person = bale, Character = "Bruce Wayne", CastOrder = 1 },
                new MovieCast { Person = ledger, Character = "The Joker", CastOrder = 2 }
            ]
        };

        var interstellar = new Movie
        {
            Title = "Interstellar",
            Overview = "With Earth's crops failing, a team of explorers travels through a wormhole in search of a new home for humanity.",
            ReleaseDate = new DateOnly(2014, 11, 7),
            Runtime = 169,
            Status = MovieStatus.Released,
            LanguageId = english?.Id,
            VoteAverage = 8.7,
            VoteCount = 52_330,
            Popularity = 95.3,
            Genres = [genres["sci-fi"], genres["drama"]],
            Cast =
            [
                new MovieCast { Person = mcconaughey, Character = "Cooper", CastOrder = 1 }
            ]
        };

        var duneTwo = new Movie
        {
            Title = "Dune: Part Two",
            Overview = "Paul Atreides unites with the Fremen to wage war against the House Harkonnen, torn between love and the fate of the universe.",
            ReleaseDate = new DateOnly(2024, 3, 1),
            Runtime = 166,
            Status = MovieStatus.Released,
            LanguageId = english?.Id,
            VoteAverage = 8.5,
            VoteCount = 44_870,
            Popularity = 118.7,
            Genres = [genres["sci-fi"], genres["action"], genres["drama"]],
            Cast =
            [
                new MovieCast { Person = chalamet, Character = "Paul Atreides", CastOrder = 1 },
                new MovieCast { Person = zendaya, Character = "Chani", CastOrder = 2 }
            ]
        };

        var parasite = new Movie
        {
            Title = "Parasite",
            Overview = "Greed and class discrimination threaten the newly formed symbiotic relationship between the wealthy Park family and the destitute Kim clan.",
            ReleaseDate = new DateOnly(2019, 5, 30),
            Runtime = 132,
            Status = MovieStatus.Released,
            LanguageId = korean?.Id,
            VoteAverage = 8.5,
            VoteCount = 39_640,
            Popularity = 71.9,
            Genres = [genres["thriller"], genres["drama"]],
            Cast =
            [
                new MovieCast { Person = song, Character = "Kim Ki-taek", CastOrder = 1 }
            ]
        };

        var spiritedAway = new Movie
        {
            Title = "Spirited Away",
            Overview = "A ten-year-old girl wanders into a world of spirits and must work in a bathhouse to free her parents and return home.",
            ReleaseDate = new DateOnly(2001, 7, 20),
            Runtime = 125,
            Status = MovieStatus.Released,
            LanguageId = japanese?.Id,
            VoteAverage = 8.6,
            VoteCount = 46_210,
            Popularity = 80.6,
            Genres = [genres["animation"], genres["fantasy"]]
        };

        var furyRoad = new Movie
        {
            Title = "Mad Max: Fury Road",
            Overview = "In a post-apocalyptic wasteland, Max joins Furiosa and a band of rebels fleeing a tyrant across the desert.",
            ReleaseDate = new DateOnly(2015, 5, 15),
            Runtime = 120,
            Status = MovieStatus.Released,
            LanguageId = english?.Id,
            VoteAverage = 8.1,
            VoteCount = 51_780,
            Popularity = 60.7,
            Genres = [genres["action"], genres["sci-fi"]],
            Cast =
            [
                new MovieCast { Person = theron, Character = "Imperator Furiosa", CastOrder = 1 }
            ]
        };

        var everything = new Movie
        {
            Title = "Everything Everywhere All at Once",
            Overview = "A laundromat owner is swept into a multiversal fight she never asked for, and only she can save existence by exploring the lives she never lived.",
            ReleaseDate = new DateOnly(2022, 3, 25),
            Runtime = 139,
            Status = MovieStatus.Released,
            LanguageId = english?.Id,
            VoteAverage = 7.8,
            VoteCount = 33_250,
            Popularity = 55.1,
            Genres = [genres["action"], genres["comedy"], genres["sci-fi"]],
            Cast =
            [
                new MovieCast { Person = yeoh, Character = "Evelyn Wang", CastOrder = 1 }
            ]
        };

        db.Movies.AddRange(inception, darkKnight, interstellar, duneTwo, parasite, spiritedAway, furyRoad, everything);

        // ── TV shows ──────────────────────────────────────────────────────
        var severance = new TvShow
        {
            Name = "Severance",
            Overview = "Office workers whose memories have been surgically divided between work and personal life begin to question the arrangement.",
            FirstAirDate = new DateOnly(2022, 2, 18),
            Status = TvShowStatus.Returning,
            Type = TvShowType.Scripted,
            NumberOfSeasons = 2,
            NumberOfEpisodes = 19,
            EpisodeRuntime = 50,
            InProduction = true,
            LanguageId = english?.Id,
            VoteAverage = 8.7,
            VoteCount = 14_320,
            Popularity = 64.8,
            Genres = [genres["sci-fi"], genres["thriller"], genres["drama"]]
        };

        var theBear = new TvShow
        {
            Name = "The Bear",
            Overview = "A young chef from fine dining returns to Chicago to run his family's sandwich shop.",
            FirstAirDate = new DateOnly(2022, 6, 23),
            Status = TvShowStatus.Returning,
            Type = TvShowType.Scripted,
            NumberOfSeasons = 4,
            NumberOfEpisodes = 38,
            EpisodeRuntime = 30,
            LanguageId = english?.Id,
            VoteAverage = 8.6,
            VoteCount = 11_940,
            Popularity = 58.2,
            Genres = [genres["comedy"], genres["drama"]]
        };

        db.TvShows.AddRange(severance, theBear);

        await db.SaveChangesAsync();

        // ── Reviews (need the movie ids, so they go in after the save) ─────
        var admin = await db.Users.FirstAsync(u => u.Username == "admin");
        var john  = await db.Users.FirstAsync(u => u.Username == "johndoe");

        db.Reviews.AddRange(
            new Review
            {
                UserId = john.Id, MediaType = MediaType.Movie, MediaId = inception.Id, MovieId = inception.Id,
                Title = "Still the one I show people",
                Body = "The layered structure earns its runtime. What I like most is that the rules of the dream levels are set up early and then used exactly as promised, so the last act feels like a payoff instead of a trick.",
                Rating = 9, LikeCount = 6
            },
            new Review
            {
                UserId = admin.Id, MediaType = MediaType.Movie, MediaId = darkKnight.Id, MovieId = darkKnight.Id,
                Title = "A crime film wearing a cape",
                Body = "The Joker is written as an agent of chaos rather than a villain with a plan, which is what makes the interrogation scene work. The pacing in the middle drags a little.",
                Rating = 9, LikeCount = 11
            },
            new Review
            {
                UserId = john.Id, MediaType = MediaType.Movie, MediaId = duneTwo.Id, MovieId = duneTwo.Id,
                Title = "Big, loud, and better than the first",
                Body = "The sound design does a lot of the storytelling. Paul's turn is telegraphed from the first act, which I think is the point.",
                Rating = 8, ContainsSpoilers = true, LikeCount = 3
            },
            new Review
            {
                UserId = john.Id, MediaType = MediaType.Movie, MediaId = parasite.Id, MovieId = parasite.Id,
                Title = "Tonal shifts that actually land",
                Body = "It changes register three times and never loses the thread. The basement reveal re-frames everything before it.",
                Rating = 10, ContainsSpoilers = true, LikeCount = 8
            },
            new Review
            {
                UserId = admin.Id, MediaType = MediaType.TvShow, MediaId = severance.Id, TvShowId = severance.Id,
                Title = "Best premise on TV right now",
                Body = "The show treats the office as a horror set and it works. Season one's finale is the strongest hour of television I watched that year.",
                Rating = 9, LikeCount = 5
            });

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded demo catalog: 8 movies, 2 TV shows, 5 reviews");
    }

    private static Person NewPerson(
        string name, KnownForDepartment department, string placeOfBirth,
        DateOnly birthday, double popularity, string biography)
        => new()
        {
            Name = name,
            KnownForDepartment = department,
            PlaceOfBirth = placeOfBirth,
            Birthday = birthday,
            Popularity = popularity,
            Biography = biography
        };
}
