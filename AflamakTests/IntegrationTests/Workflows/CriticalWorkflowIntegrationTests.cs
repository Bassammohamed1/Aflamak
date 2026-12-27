using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AflamakTests.IntegrationTests.Workflows;

public class CriticalWorkflowIntegrationTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static void SeedRequiredData(AppDbContext db)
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
                Id = 101,
                Name = "Actor 1",
                AnotherLangName = "Actor 1"
            },
            new Actor
            {
                Id = 102,
                Name = "Actor 2",
                AnotherLangName = "Actor 2"
            }
        );

        db.SaveChanges();
    }

    [Fact]
    public async Task FilmCreationWorkflow_SavesFilmAndSelectedActors()
    {
        using var db = CreateDb();
        SeedRequiredData(db);

        var uow = new UnitOfWork(db);

        var film = new Film
        {
            Id = 1,
            Name = "The Test Film",
            Description = "Workflow test",
            IsSeries = false,
            Type = 1,
            Language = 1,
            Year = 2025,
            Month = 2,
            ProducerId = 1,
            CategoryId = 1,
            CountryId = 1
        };

        await uow.Films.AddFilm(film, new List<int> { 101, 102 });
        await uow.Commit();

        var loadedFilm = await uow.Films
            .GetFilmByPredicateWithAllDependencies(f => f.Id == 1);

        var selectedActors = await db.ActorFilms
            .Where(x => x.FilmId == 1)
            .ToListAsync();

        Assert.NotNull(loadedFilm);
        Assert.Equal("The Test Film", loadedFilm.Name);
        Assert.Equal(2, selectedActors.Count);
        Assert.NotNull(loadedFilm.ActorFilms);
        Assert.Equal(2, loadedFilm.ActorFilms.Count);
    }

    [Fact]
    public async Task TvShowAndEpisodesWorkflow_SavesShowPartsAndEpisodes()
    {
        using var db = CreateDb();
        SeedRequiredData(db);

        var uow = new UnitOfWork(db);

        var show = new TvShow
        {
            Id = 1,
            Name = "Test Series",
            Description = "Workflow test",
            IsSeries = true,
            Type = 1,
            Language = 1,
            Year = 2025,
            Month = 1,
            ProducerId = 1,
            CategoryId = 1,
            CountryId = 1
        };

        await uow.TvShows.AddTvShow(show, new List<int>());
        await uow.Commit();

        var part = new Part
        {
            Id = 10,
            Name = "Part 1",
            EpisodesNo = 1,
            Date = 2025,
            Month = 1,
            TvShowId = 1
        };

        await uow.Parts.Add(part);
        await uow.Commit();

        var episode = new Episode
        {
            Id = 100,
            Description = "Episode 1",
            EpisodeNo = 1,
            Date = 2025,
            PartId = 10
        };

        await uow.Episodes.Add(episode);
        await uow.Commit();

        var result = await uow.Episodes
            .GetEpisodeWithAllDependencies(100);

        Assert.NotNull(result);
        Assert.NotNull(result.Part);
        Assert.NotNull(result.Part.TvShow);

        Assert.Equal(10, result.PartId);
        Assert.Equal(1, result.Part.TvShowId);
        Assert.Equal("Test Series", result.Part.TvShow.Name);
    }
}
