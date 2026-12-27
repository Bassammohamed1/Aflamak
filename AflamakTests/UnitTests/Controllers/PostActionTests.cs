using BusinessLogicLayer.Helpers;
using BusinessLogicLayer.Services.Interfaces;
using DataAccessLayer.Models;
using FakeItEasy;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers;
using Xunit;

namespace AflamakTests.UnitTests.Controllers;

public class PostActionTests
{
    [Fact]
    public async Task Categories_Add_WhenServiceSucceeds_RedirectsToIndex()
    {
        var service = A.Fake<ICategoriesService>();
       
        A.CallTo(() => service.AddCategory(A<Category>._)).Returns(new Result { Succeeded = true });
        
        var controller = new CategoriesController(service);
        var result = await controller.Add(new Category { Name = "Drama" });
        var redirect = Assert.IsType<RedirectToActionResult>(result);
      
        Assert.Equal("Index", redirect.ActionName);
    }

    [Fact]
    public async Task Categories_Add_WhenModelStateIsInvalid_ReturnsView()
    {
        var service = A.Fake<ICategoriesService>();
        var controller = new CategoriesController(service);
       
        controller.ModelState.AddModelError("Name", "Required");
        
        var model = new Category { Name = "" };
        var result = await controller.Add(model);
        var view = Assert.IsType<ViewResult>(result);
       
        Assert.Same(model, view.Model);
      
        A.CallTo(() => service.AddCategory(A<Category>._)).MustNotHaveHappened();
    }
}
