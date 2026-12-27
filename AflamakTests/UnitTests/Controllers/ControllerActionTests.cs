using BusinessLogicLayer.Services.Interfaces;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace AflamakTests.UnitTests.Controllers;

public class ControllerActionTests
{
    [Fact]
    public void Actors_Add_Get_ReturnsView() => Assert.IsType<ViewResult>(new ActorsController(A.Fake<IActorsService>()).Add());
    [Fact]
    public void Categories_Add_Get_ReturnsView() => Assert.IsType<ViewResult>(new CategoriesController(A.Fake<ICategoriesService>()).Add());
    [Fact]
    public void Countries_Add_Get_ReturnsView() => Assert.IsType<ViewResult>(new CountriesController(A.Fake<ICountriesService>()).Add());
    [Fact]
    public void Producers_Add_Get_ReturnsView() => Assert.IsType<ViewResult>(new ProducersController(A.Fake<IProducersService>()).Add());
    [Fact]
    public void Error_Index_ReturnsView() => Assert.IsType<ViewResult>(new ErrorController().Index());
    [Fact]
    public void Roles_Index_ReturnsView()
    {
        var service = A.Fake<IRolesService>();
        A.CallTo(() => service.AllRoles()).Returns(Array.Empty<Microsoft.AspNetCore.Identity.IdentityRole>());
        Assert.IsType<ViewResult>(new RolesController(service).Index());
    }
}
