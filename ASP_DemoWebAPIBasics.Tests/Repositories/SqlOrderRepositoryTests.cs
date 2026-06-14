using ASP_DemoWebAPIBasics.DAL;
using ASP_DemoWebAPIBasics.Models;
using ASP_DemoWebAPIBasics.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ASP_DemoWebAPIBasics.Tests.Repositories;

public class SqlOrderRepositoryTests
{
    private DemoWebAPIBasicsDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<DemoWebAPIBasicsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DemoWebAPIBasicsDbContext(options);
    }

    [Fact]
    public void Save_Should_Add_Order()
    {
        var context = GetDbContext();
        var repo = new SqlOrderRepository(context);

        repo.Save(new Order { Amount = 100 });

        context.Orders.Count().Should().Be(1);
    }

    [Fact]
    public void GetAll_Should_Return_All_Orders()
    {
        var context = GetDbContext();

        context.Orders.Add(new Order { Amount = 100 });
        context.Orders.Add(new Order { Amount = 200 });

        context.SaveChanges();

        var repo = new SqlOrderRepository(context);

        var result = repo.GetAll();

        result.Count().Should().Be(2);
    }

    [Fact]
    public void GetById_Should_Return_Order()
    {
        var context = GetDbContext();

        var order = new Order { Amount = 500 };

        context.Orders.Add(order);
        context.SaveChanges();

        var repo = new SqlOrderRepository(context);

        var result = repo.GetById(order.Id);

        result.Should().NotBeNull();
        result!.Amount.Should().Be(500);
    }

    [Fact]
    public void Update_Should_Modify_Order()
    {
        var context = GetDbContext();

        var order = new Order { Amount = 100 };

        context.Orders.Add(order);
        context.SaveChanges();

        order.Amount = 999;

        var repo = new SqlOrderRepository(context);

        repo.Update(order);

        var updated = context.Orders.Find(order.Id);

        updated!.Amount.Should().Be(999);
    }

    [Fact]
    public void Delete_Should_Remove_Order()
    {
        var context = GetDbContext();

        var order = new Order { Amount = 100 };

        context.Orders.Add(order);
        context.SaveChanges();

        var repo = new SqlOrderRepository(context);

        repo.Delete(order.Id);

        context.Orders.Count().Should().Be(0);
    }
}