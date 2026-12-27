using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AflamakTests.IntegrationTests.Repositories;

public class SpecializedRepositoryIntegrationTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task SeedData(AppDbContext db)
    {
        db.Producers.Add(new Producer
        {
            Id = 1,
            Name = "Producer",
            AnotherLangName = "Producer"
        });

        db.Categories.Add(new Category
        {
            Id = 1,
            Name = "Drama"
        });

        db.Countries.Add(new Country
        {
            Id = 1,
            Name = "Egypt"
        });

        db.Actors.AddRange(
            new Actor
            {
                Id = 1,
                Name = "Actor 1",
                AnotherLangName = "Actor 1"
            },
            new Actor
            {
                Id = 2,
                Name = "Actor 2",
                AnotherLangName = "Actor 2"
            });

        db.Films.Add(new Film
        {
            Id = 1,
            Name = "Test Film",
            Description = "Film Description",
            IsSeries = false,
            Type = 1,
            Language = 1,
            Year = 2025,
            Month = 1,
            ProducerId = 1,
            CategoryId = 1,
            CountryId = 1
        });

        db.TvShows.Add(new TvShow
        {
            Id = 1,
            Name = "Test Show",
            Description = "Show Description",
            IsSeries = true,
            Type = 1,
            Language = 1,
            Year = 2025,
            Month = 1,
            ProducerId = 1,
            CategoryId = 1,
            CountryId = 1
        });

        db.Parts.AddRange(
            new Part
            {
                Id = 1,
                Name = "Part 1",
                EpisodesNo = 2,
                Date = 2025,
                Month = 1,
                TvShowId = 1
            },
            new Part
            {
                Id = 2,
                Name = "Part 2",
                EpisodesNo = 1,
                Date = 2025,
                Month = 2,
                TvShowId = 1
            });

        db.Episodes.AddRange(
            new Episode
            {
                Id = 1,
                Description = "Episode 1",
                EpisodeNo = 1,
                Date = 2025,
                PartId = 1
            },
            new Episode
            {
                Id = 2,
                Description = "Episode 2",
                EpisodeNo = 2,
                Date = 2025,
                PartId = 1
            },
            new Episode
            {
                Id = 3,
                Description = "Episode 3",
                EpisodeNo = 1,
                Date = 2025,
                PartId = 2
            });

        db.ActorFilms.Add(new ActorFilms
        {
            FilmId = 1,
            ActorId = 1
        });

        db.ActorTvShows.Add(new ActorTvShows
        {
            TvShowId = 1,
            ActorId = 2
        });

        await db.SaveChangesAsync();
    }

    // FILMS REPOSITORY

    [Fact]
    public async Task FilmsRepository_GetFilmsWithAllDependencies_ReturnsFilms()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new FilmsRepository(db);

        var result = repo.GetFilmsWithAllDependencies(
            1, 10, null, null, null, null).ToList();

        Assert.NotEmpty(result);
        Assert.Equal("Test Film", result[0].Name);
        Assert.NotNull(result[0].Producer);
        Assert.NotNull(result[0].Category);
        Assert.NotNull(result[0].Country);
        Assert.NotEmpty(result[0].ActorFilms);
    }

    [Fact]
    public async Task FilmsRepository_GetFilmByPredicateWithAllDependencies_ReturnsFilm()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new FilmsRepository(db);

        var result = await repo.GetFilmByPredicateWithAllDependencies(
            f => f.Id == 1);

        Assert.NotNull(result);
        Assert.Equal("Test Film", result.Name);
        Assert.NotNull(result.Producer);
        Assert.NotNull(result.Category);
        Assert.NotNull(result.Country);
        Assert.NotEmpty(result.ActorFilms);
    }

    [Fact]
    public async Task FilmsRepository_AddFilm_PersistsFilmAndActorLinks()
    {
        using var db = CreateDb();

        db.Actors.AddRange(
            new Actor { Id = 10, Name = "Actor 10", AnotherLangName = "Actor 10" },
            new Actor { Id = 11, Name = "Actor 11", AnotherLangName = "Actor 11" });

        db.Producers.Add(new Producer
        {
            Id = 1,
            Name = "Producer",
            AnotherLangName = "Producer"
        });

        db.Categories.Add(new Category { Id = 1, Name = "Drama" });
        db.Countries.Add(new Country { Id = 1, Name = "Egypt" });

        await db.SaveChangesAsync();

        var repo = new FilmsRepository(db);

        var film = new Film
        {
            Name = "New Film",
            Description = "Description",
            IsSeries = false,
            Type = 1,
            Language = 1,
            Year = 2025,
            Month = 1,
            ProducerId = 1,
            CategoryId = 1,
            CountryId = 1
        };

        await repo.AddFilm(film, new List<int> { 10, 11 });
        await db.SaveChangesAsync();

        Assert.NotEqual(0, film.Id);
        Assert.Equal(2, await db.ActorFilms.CountAsync(
            x => x.FilmId == film.Id));
    }

    // TV SHOWS REPOSITORY

    [Fact]
    public async Task TvShowsRepository_GetTvShowsWithAllDependencies_ReturnsShows()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new TvShowsRepository(db);

        var result = repo.GetTvShowsWithAllDependencies(
            1, 10, null, null, null, null).ToList();

        Assert.NotEmpty(result);
        Assert.Equal("Test Show", result[0].Name);
        Assert.NotNull(result[0].Producer);
        Assert.NotNull(result[0].Category);
        Assert.NotNull(result[0].Country);
        Assert.NotEmpty(result[0].ActorTvShows);
    }

    [Fact]
    public async Task TvShowsRepository_GetTvShowByPredicateWithAllDependencies_ReturnsShow()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new TvShowsRepository(db);

        var result = await repo.GetTvShowByPredicateWithAllDependencies(
            t => t.Id == 1);

        Assert.NotNull(result);
        Assert.Equal("Test Show", result.Name);
        Assert.NotNull(result.Producer);
        Assert.NotNull(result.Category);
        Assert.NotNull(result.Country);
        Assert.NotEmpty(result.ActorTvShows);
    }

    // PARTS REPOSITORY

    [Fact]
    public async Task PartsRepository_GetPartWithAllDependencies_ReturnsPart()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new PartsRepository(db);

        var result = await repo.GetPartWithAllDependencies(1);

        Assert.NotNull(result);
        Assert.Equal("Part 1", result.Name);
        Assert.NotNull(result.TvShow);
        Assert.Equal("Test Show", result.TvShow.Name);
        Assert.NotNull(result.TvShow.Producer);
    }

    [Fact]
    public async Task PartsRepository_GetAllPartsWithAllDependencies_ReturnsParts()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new PartsRepository(db);

        var result = repo.GetAllPartsWithAllDependencies(1, 10).ToList();

        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, p => Assert.NotNull(p.TvShow));
    }

    [Fact]
    public async Task PartsRepository_FilterByTvShowId_ReturnsOnlyMatchingParts()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new PartsRepository(db);

        var result = repo.GetFilteredPartsByTvShowIdWithAllDependencies(1)
            .ToList();

        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, p => Assert.Equal(1, p.TvShowId));
    }

    // EPISODES REPOSITORY

    [Fact]
    public async Task EpisodesRepository_GetEpisodeWithAllDependencies_ReturnsEpisode()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new EpisodesRepository(db);

        var result = await repo.GetEpisodeWithAllDependencies(1);

        Assert.NotNull(result);
        Assert.Equal("Episode 1", result.Description);
        Assert.NotNull(result.Part);
        Assert.Equal("Part 1", result.Part.Name);
        Assert.NotNull(result.Part.TvShow);
        Assert.Equal("Test Show", result.Part.TvShow.Name);
    }

    [Fact]
    public async Task EpisodesRepository_GetAllEpisodesWithAllDependencies_ReturnsEpisodes()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new EpisodesRepository(db);

        var result = repo.GetAllEpisodesWithAllDependencies(1, 10).ToList();

        Assert.NotEmpty(result);
        Assert.Equal(3, result.Count);
        Assert.All(result, e => Assert.NotNull(e.Part));
    }

    [Fact]
    public async Task EpisodesRepository_FilterByPartId_ReturnsOnlyMatchingEpisodes()
    {
        using var db = CreateDb();
        await SeedData(db);

        var repo = new EpisodesRepository(db);

        var result = repo.GetFilteredEpisodesByPartIdWithAllDependencies(1)
            .ToList();

        Assert.NotEmpty(result);
        Assert.Equal(2, result.Count);
        Assert.All(result, e => Assert.Equal(1, e.PartId));
    }
}
