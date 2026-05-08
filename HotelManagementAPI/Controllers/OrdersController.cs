using Microsoft.AspNetCore.Mvc;
using HotelManagementAPI.Services;
using HotelManagementAPI.Dtos;
using HotelManagementAPI.Models;


namespace HotelManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<ActionResult<OrderResponseDto>> CreateOrder([FromBody] OrderDto orderDto)
        {
            if (orderDto == null)
            {
                return BadRequest("Order details are required");
            }

            var orderResponse = await _orderService.CreateOrderAsync(orderDto);
            return Ok(orderResponse);
        }
    }
}