using DataAccessLayer.Data;
using DataAccessLayer.Models;
using DataAccessLayer.Repository;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AflamakTests.IntegrationTests.Repositories;

public class GenericRepositoryIntegrationTests
{
    private static AppDbContext CreateDb() => new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

    [Fact]
    public async Task Add_Get_Update_Delete_Category_Works()
    {
        var db = CreateDb();
        var repo = new Repository<Category>(db);
        var category = new Category { Name = "Drama" };

        await repo.Add(category);
        await db.SaveChangesAsync();

        var loaded = await repo.Get(category.Id);

        Assert.Equal("Drama", loaded.Name);
        loaded.Name = "Comedy"; repo.Update(loaded);

        await db.SaveChangesAsync();
        Assert.Equal("Comedy", (await repo.Get(category.Id)).Name);

        repo.Delete(loaded); await db.SaveChangesAsync();
        Assert.Null(await repo.Get(category.Id));
    }

    [Fact]
    public async Task GetAllByPredicate_ReturnsOnlyMatchingEntities()
    {
        using var db = CreateDb();
        var repo = new Repository<Category>(db);

        await repo.Add(new Category { Name = "Drama" }); await repo.Add(new Category { Name = "Comedy" }); await db.SaveChangesAsync();

        var result = repo.GetAllByPredicate(c => c.Name == "Drama").ToList();

        Assert.Single(result);
        Assert.Equal("Drama", result[0].Name);
    }

    [Fact]
    public async Task GetAll_WithPaging_ReturnsRequestedPage()
    {
        using var db = CreateDb();
        var repo = new Repository<Category>(db);

        for (var i = 1; i <= 5; i++)
            await repo.Add(new Category { Name = $"Category {i}" });

        await db.SaveChangesAsync();
        var result = repo.GetAll(2, 2).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Category 3", result[0].Name);
    }
}
