using ASP_DemoWebAPIBasics.Controllers;
using ASP_DemoWebAPIBasics.Models;
using ASP_DemoWebAPIBasics.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ASP_DemoWebAPIBasics.Tests.Controllers;

public class OrdersApiControllerTests
{
    private readonly Mock<IOrderService> _serviceMock;

    private readonly OrdersApiController _controller;

    public OrdersApiControllerTests()
    {
        _serviceMock = new Mock<IOrderService>();

        _controller = new OrdersApiController(
            _serviceMock.Object);
    }

    [Fact]
    public void PlaceOrder_Should_Return_Ok()
    {
        var order = new Order
        {
            Amount = 1000
        };

        var result = _controller.PlaceOrder(order);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void GetAll_Should_Return_Ok()
    {
        _serviceMock.Setup(x => x.GetAll())
            .Returns(new List<Order>());

        var result = _controller.GetAll();

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void GetById_Should_Return_Ok_When_Order_Exists()
    {
        _serviceMock.Setup(x => x.GetById(1))
            .Returns(new Order());

        var result = _controller.GetById(1);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void GetById_Should_Return_NotFound()
    {
        _serviceMock.Setup(x => x.GetById(1))
            .Returns((Order?)null);

        var result = _controller.GetById(1);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public void Update_Should_Return_Ok()
    {
        var order = new Order
        {
            Id = 1,
            Amount = 100
        };

        var result = _controller.Update(1, order);

        Assert.IsType<OkResult>(result);
    }

    [Fact]
    public void Update_Should_Return_BadRequest()
    {
        var order = new Order
        {
            Id = 2,
            Amount = 100
        };

        var result = _controller.Update(1, order);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public void Delete_Should_Return_Ok()
    {
        var result = _controller.Delete(1);

        Assert.IsType<OkResult>(result);
    }
}