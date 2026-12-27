using BusinessLogicLayer.Services;
using DataAccessLayer.Models;
using DataAccessLayer.Repository.Interfaces;
using FakeItEasy;
using Xunit;

namespace AflamakTests.UnitTests.Services;

public class BasicCrudServiceTests
{
    [Fact]
    public async Task Categories_AddCategory_CommitsAndReturnsSuccess()
    {
        var uow = A.Fake<IUnitOfWork>();
        var repo = A.Fake<IRepository<Category>>();

        A.CallTo(() => uow.Categories).Returns(repo);
        A.CallTo(() => repo.Add(A<Category>._)).ReturnsLazily((Category x) => Task.FromResult(x));
        A.CallTo(() => uow.Commit()).Returns(1);

        var result = await new CategoriesService(uow).AddCategory(new Category { Name = "Drama" });

        Assert.True(result.Succeeded);

        A.CallTo(() => uow.Commit()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Categories_AddCategory_WhenCommitDoesNotSave_ReturnsFailure()
    {
        var uow = A.Fake<IUnitOfWork>(); var repo = A.Fake<IRepository<Category>>();

        A.CallTo(() => uow.Categories).Returns(repo);
        A.CallTo(() => repo.Add(A<Category>._)).ReturnsLazily((Category x) => Task.FromResult(x));
        A.CallTo(() => uow.Commit()).Returns(0);

        Assert.False((await new CategoriesService(uow).AddCategory(new Category { Name = "Drama" })).Succeeded);
    }

    [Fact]
    public async Task Countries_AddCountry_CommitsAndReturnsSuccess()
    {
        var uow = A.Fake<IUnitOfWork>(); var repo = A.Fake<IRepository<Country>>();
        A.CallTo(() => uow.Countries).Returns(repo);
        A.CallTo(() => repo.Add(A<Country>._)).ReturnsLazily((Country x) => Task.FromResult(x));
        A.CallTo(() => uow.Commit()).Returns(1);

        Assert.True((await new CountriesService(uow).AddCountry(new Country { Name = "Egypt" })).Succeeded);
    }

    [Fact]
    public async Task Producers_DeleteProducer_CommitsAndReturnsSuccess()
    {
        var uow = A.Fake<IUnitOfWork>(); var repo = A.Fake<IRepository<Producer>>();

        A.CallTo(() => uow.Producers).Returns(repo);
        A.CallTo(() => repo.Delete(A<Producer>._)).ReturnsLazily((Producer x) => x);
        A.CallTo(() => uow.Commit()).Returns(1);

        Assert.True((await new ProducersService(uow).DeleteProducer(new Producer { Id = 3 })).Succeeded);
    }

    [Fact]
    public async Task Episodes_AddEpisode_CommitsAndReturnsSuccess()
    {
        var uow = A.Fake<IUnitOfWork>(); var repo = A.Fake<IEpisodesRepository>();

        A.CallTo(() => uow.Episodes).Returns(repo);
        A.CallTo(() => repo.Add(A<Episode>._)).ReturnsLazily((Episode x) => Task.FromResult(x));
        A.CallTo(() => uow.Commit()).Returns(1);

        Assert.True((await new EpisodesService(uow).AddEpisode(new Episode { Description = "Episode", PartId = 1 })).Succeeded);
    }

    [Fact]
    public async Task Parts_DeletePart_CommitsAndReturnsSuccess()
    {
        var uow = A.Fake<IUnitOfWork>(); var repo = A.Fake<IPartsRepository>();

        A.CallTo(() => uow.Parts).Returns(repo);
        A.CallTo(() => repo.Delete(A<Part>._)).ReturnsLazily((Part x) => x);
        A.CallTo(() => uow.Commit()).Returns(1);

        Assert.True((await new PartsService(uow).DeletePart(new Part { Id = 1 })).Succeeded);
    }

    [Fact]
    public async Task Actors_AddActor_WithoutClientFile_ReturnsFailure()
    {
        var uow = A.Fake<IUnitOfWork>();

        var result = await new ActorsService(uow).AddActor(new Actor { Name = "Actor" });
        Assert.False(result.Succeeded);
        Assert.Equal("clientFile is missing.", result.Error);

        A.CallTo(() => uow.Commit()).MustNotHaveHappened();
    }

    [Fact]
    public async Task Films_GetFilmById_UsesRepository()
    {
        var uow = A.Fake<IUnitOfWork>(); var repo = A.Fake<IFilmsRepository>();
        var film = new Film { Id = 7, Name = "Film" };

        A.CallTo(() => uow.Films).Returns(repo);
        A.CallTo(() => repo.GetFilmByPredicateWithAllDependencies(A<System.Linq.Expressions.Expression<Func<Film,bool>>>._)).Returns(film);
        
        var result = await new FilmsService(uow).GetFilmByID(7);

        Assert.Same(film, result);
    }

    [Fact]
    public async Task TvShows_GetTvShowById_UsesRepository()
    {
        var uow = A.Fake<IUnitOfWork>(); var repo = A.Fake<ITvShowsRepository>();
        var show = new TvShow { Id = 9, Name = "Show" };

        A.CallTo(() => uow.TvShows).Returns(repo);
        A.CallTo(() => repo.GetTvShowByPredicateWithAllDependencies(A<System.Linq.Expressions.Expression<Func<TvShow,bool>>>._)).Returns(show);
       
        Assert.Same(show, await new TvShowsService(uow).GetTvShowByID(9));
    }
}
