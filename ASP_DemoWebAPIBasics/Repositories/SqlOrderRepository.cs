using ASP_DemoWebAPIBasics.Models;
using ASP_DemoWebAPIBasics.DAL;

namespace ASP_DemoWebAPIBasics.Repositories
{
    public class SqlOrderRepository : IOrderRepository
    {
        private readonly DemoWebAPIBasicsDbContext _dbContext;

        public SqlOrderRepository(DemoWebAPIBasicsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Save(Order order)
        {
            _dbContext.Orders.Add(order);
            _dbContext.SaveChanges();
            Console.WriteLine($"Order saved successfully: {order.Id}");
        }

        public IEnumerable<Order> GetAll()
{
    return _dbContext.Orders.ToList();
}

public Order? GetById(int id)
{
    return _dbContext.Orders.Find(id);
}

public void Update(Order order)
{
    _dbContext.Orders.Update(order);
    _dbContext.SaveChanges();
}

public void Delete(int id)
{
    var order = _dbContext.Orders.Find(id);

    if (order != null)
    {
        _dbContext.Orders.Remove(order);
        _dbContext.SaveChanges();
    }
}
    }
}
