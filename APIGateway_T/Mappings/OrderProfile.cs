using APIGateway_T.DTOs;
using APIGateway_T.Models;
using AutoMapper;

namespace APIGateway_T.Mappings
{
    public class OrderProfile:Profile
    {
        public OrderProfile()
        {
            CreateMap<OrderCreateDto, Order>();
            CreateMap<Order, OrderResponseDto>();
        }
    }
}
