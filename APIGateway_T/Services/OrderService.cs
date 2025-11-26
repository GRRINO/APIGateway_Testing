using APIGateway_T.DTOs;
using APIGateway_T.Models;
using APIGateway_T.Repository;
using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;

namespace APIGateway_T.Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository repo , IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<List<OrderResponseDto>> GetAllAsync() => _mapper.Map<List<OrderResponseDto?>>(await _repo.GetAllAsync());

        public async Task<OrderResponseDto?> GetByIdAsync(int id)
        {
            var order = await _repo.GetIdByAsync(id);
            return order == null ? null : _mapper.Map<OrderResponseDto>(order);
        }

        public async Task<OrderResponseDto> CreateAsync(OrderCreateDto dto)
        {
            var order =  _mapper.Map<Order>(dto);
            await _repo.AddAsync(order);
            await _repo.SaveAsync();
            return _mapper.Map<OrderResponseDto>(order);
        }

    }
}
