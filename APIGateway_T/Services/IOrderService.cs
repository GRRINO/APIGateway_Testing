using APIGateway_T.DTOs;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;

namespace APIGateway_T.Services
{
    public interface IOrderService
    {
        Task<List<OrderResponseDto>> GetAllAsync();

        Task<OrderResponseDto?> GetByIdAsync(int id);

        Task<OrderResponseDto> CreateAsync(OrderCreateDto dto);


    }
}
