using APIGateway_T.DTOs;

namespace APIGateway_T.Services
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllAsync();

        Task<UserResponseDto?> GetByIdAsync(int id);

        Task<UserResponseDto> AddAsync(UserCreateDto dto);

    }
}
