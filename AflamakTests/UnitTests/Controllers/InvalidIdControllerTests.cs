using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Repository.Interfaces;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace AflamakTests.UnitTests.Controllers;

public class InvalidIdControllerTests
{
    [Fact] public async Task Actors_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new ActorsController(A.Fake<IActorsService>()).Update(0));
    [Fact] public async Task Actors_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new ActorsController(A.Fake<IActorsService>()).Delete(0));
    [Fact] public async Task Categories_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new CategoriesController(A.Fake<ICategoriesService>()).Update(0));
    [Fact] public async Task Categories_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new CategoriesController(A.Fake<ICategoriesService>()).Delete(0));
    [Fact] public async Task Countries_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new CountriesController(A.Fake<ICountriesService>()).Update(0));
    [Fact] public async Task Countries_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new CountriesController(A.Fake<ICountriesService>()).Delete(0));
    [Fact] public async Task Episodes_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new EpisodesController(A.Fake<IEpisodesService>(), A.Fake<IPartsService>()).Update(0));
    [Fact] public async Task Episodes_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new EpisodesController(A.Fake<IEpisodesService>(), A.Fake<IPartsService>()).Delete(0));
    [Fact] public async Task Films_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new FilmsController(A.Fake<IFilmsService>()).Update(0));
    [Fact] public async Task Films_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new FilmsController(A.Fake<IFilmsService>()).Delete(0));
    [Fact] public async Task Parts_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new PartsController(A.Fake<ITvShowsService>(), A.Fake<IPartsService>()).Update(0));
    [Fact] public async Task Parts_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new PartsController(A.Fake<ITvShowsService>(), A.Fake<IPartsService>()).Delete(0));
    [Fact] public async Task Producers_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new ProducersController(A.Fake<IProducersService>()).Update(0));
    [Fact] public async Task Producers_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new ProducersController(A.Fake<IProducersService>()).Delete(0));
    [Fact] public async Task TvShows_Update_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new TvShowsController(A.Fake<IUnitOfWork>(), A.Fake<ITvShowsService>()).Update(0));
    [Fact] public async Task TvShows_Delete_InvalidId_ReturnsBadRequest() => Assert.IsType<BadRequestObjectResult>(await new TvShowsController(A.Fake<IUnitOfWork>(), A.Fake<ITvShowsService>()).Delete(0));
}
