using APIGateway_T.DTOs;
using APIGateway_T.Models;
using APIGateway_T.Repository;
using AutoMapper;

namespace APIGateway_T.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repo,IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<List<UserResponseDto>> GetAllAsync() => _mapper.Map<List<UserResponseDto>>(await _repo.GetAllAsync());

        public async Task<UserResponseDto> GetByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);
            return user == null ? null : _mapper.Map<UserResponseDto>(user);
        }

        public async Task<UserResponseDto> AddAsync(UserCreateDto dto)
        {
            var user = _mapper.Map<User>(dto);
            await _repo.AddAsync(user);
            await _repo.SaveAsync();
            return _mapper.Map<UserResponseDto>(user);

        }
    }
}
