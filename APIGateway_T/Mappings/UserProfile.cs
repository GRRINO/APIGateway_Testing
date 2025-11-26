using APIGateway_T.DTOs;
using APIGateway_T.Models;
using AutoMapper;

namespace APIGateway_T.Mappings
{
    public class UserProfile:Profile
    {
        public UserProfile()
        {
            CreateMap<UserCreateDto, User>();
            CreateMap<User, UserResponseDto>();
        }
    }
}
