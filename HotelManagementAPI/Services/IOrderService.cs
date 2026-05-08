using HotelManagementAPI.Models;
using HotelManagementAPI.Dtos;

namespace HotelManagementAPI.Services
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(OrderDto orderDto);
    }
}
