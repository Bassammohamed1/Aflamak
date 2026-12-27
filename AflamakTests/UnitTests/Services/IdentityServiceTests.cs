using BusinessLogicLayer.Services;
using BusinessLogicLayer.DTOs;
using FakeItEasy;
using Microsoft.AspNetCore.Identity;
using Xunit;

namespace AflamakTests.UnitTests.Services;

public class IdentityServiceTests
{
    [Fact]
    public async Task Roles_CreateRole_WhenRoleDoesNotExist_CreatesRole()
    {
        var store = A.Fake<IRoleStore<IdentityRole>>();
        var manager = A.Fake<RoleManager<IdentityRole>>(_ => _.WithArgumentsForConstructor(() => new RoleManager<IdentityRole>(store, null, null, null, null)));
       
        A.CallTo(() => manager.RoleExistsAsync("Editor")).Returns(false);
        A.CallTo(() => manager.CreateAsync(A<IdentityRole>.That.Matches(r => r.Name == "Editor"))).Returns(IdentityResult.Success);
       
        var service = new RolesService(manager);
       
        Assert.True((await service.CreateRole("Editor")).Succeeded);
    }

    [Fact]
    public async Task Users_ManageRoles_WhenUserDoesNotExist_ReturnsFailure()
    {
        var userStore = A.Fake<IUserStore<IdentityUser>>();
        var userManager = A.Fake<UserManager<IdentityUser>>(_ => _.WithArgumentsForConstructor(() => new UserManager<IdentityUser>(userStore, null, null, null, null, null, null, null, null)));
        var roleStore = A.Fake<IRoleStore<IdentityRole>>();
        var roleManager = A.Fake<RoleManager<IdentityRole>>(_ => _.WithArgumentsForConstructor(() => new RoleManager<IdentityRole>(roleStore, null, null, null, null)));
       
        A.CallTo(() => userManager.FindByIdAsync("missing")).Returns((IdentityUser)null);
        
        var result = await new UsersService(userManager, roleManager).ManageRoles(new UserRolesDTO { UserId = "missing" });
        
        Assert.False(result.Succeeded);
        Assert.Equal("User is null.", result.Error);
    }
}
