using ASP_DemoWebAPIBasics.Models;
using ASP_DemoWebAPIBasics.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP_DemoWebAPIBasics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersApiController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersApiController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public IActionResult PlaceOrder([FromBody] Order order)
        {
            try
            {
                if(ModelState.IsValid) {
                    _orderService.PlaceOrder(order);
                    return Ok(new { Message = "Order placed successfully." });
                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return BadRequest(ModelState);
            }
        }

        [HttpGet]
public IActionResult GetAll()
{
    return Ok(_orderService.GetAll());
}

[HttpGet("{id}")]
public IActionResult GetById(int id)
{
    var order = _orderService.GetById(id);

    if (order == null)
        return NotFound();

    return Ok(order);
}
[HttpPut("{id}")]
public IActionResult Update(int id, Order order)
{
    if (id != order.Id)
        return BadRequest();

    _orderService.Update(order);

    return Ok();
}

[HttpDelete("{id}")]
public IActionResult Delete(int id)
{
    _orderService.Delete(id);

    return Ok();
}
    }
}
