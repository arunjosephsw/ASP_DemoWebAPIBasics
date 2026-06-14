using ASP_DemoWebAPIBasics.Models;
using ASP_DemoWebAPIBasics.Notifications;
using ASP_DemoWebAPIBasics.Payments;
using ASP_DemoWebAPIBasics.Repositories;
using ASP_DemoWebAPIBasics.Services;
using Moq;

namespace ASP_DemoWebAPIBasics.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repoMock;
    private readonly Mock<IPaymentProcessor> _paymentMock;
    private readonly Mock<INotifier> _notifierMock;

    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _repoMock = new Mock<IOrderRepository>();

        _paymentMock = new Mock<IPaymentProcessor>();

        _notifierMock = new Mock<INotifier>();

        _service = new OrderService(
            _repoMock.Object,
            _paymentMock.Object,
            _notifierMock.Object);
    }

    [Fact]
    public void PlaceOrder_Should_Process_Save_And_Notify()
    {
        var order = new Order
        {
            Amount = 1000
        };

        _service.PlaceOrder(order);

        _paymentMock.Verify(
            x => x.ProcessPayment(1000),
            Times.Once);

        _repoMock.Verify(
            x => x.Save(order),
            Times.Once);

        _notifierMock.Verify(
            x => x.Send(It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public void GetAll_Should_Return_Orders()
    {
        var orders = new List<Order>
        {
            new() { Id = 1, Amount = 100 }
        };

        _repoMock.Setup(x => x.GetAll())
            .Returns(orders);

        var result = _service.GetAll();

        Assert.Single(result);
    }

    [Fact]
    public void GetById_Should_Return_Order()
    {
        var order = new Order
        {
            Id = 1,
            Amount = 500
        };

        _repoMock.Setup(x => x.GetById(1))
            .Returns(order);

        var result = _service.GetById(1);

        Assert.NotNull(result);
    }

    [Fact]
    public void Update_Should_Call_Repository()
    {
        var order = new Order
        {
            Id = 1,
            Amount = 999
        };

        _service.Update(order);

        _repoMock.Verify(
            x => x.Update(order),
            Times.Once);
    }

    [Fact]
    public void Delete_Should_Call_Repository()
    {
        _service.Delete(1);

        _repoMock.Verify(
            x => x.Delete(1),
            Times.Once);
    }
}