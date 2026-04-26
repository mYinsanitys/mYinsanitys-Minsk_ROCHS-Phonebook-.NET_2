using AutoMapper;
using phonebook_api.Application.DTOs.Users;
using phonebook_api.Application.Exceptions;
using phonebook_api.Application.Interfaces;

namespace phonebook_api.Application.Services
{
    public class UserAdminService
    {
        private readonly IUserRepository _userRepo;
        private readonly IMapper _mapper;

        public UserAdminService(IUserRepository userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }

        public async Task<List<UserResponse>> GetAllUsersAsync()
        {
            var users = await _userRepo.GetAllAsync();
            return _mapper.Map<List<UserResponse>>(users);
        }

        public async Task<UserResponse> GetByIdAsync(long id)
        {
            var user = await _userRepo.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("Пользователь не найден");

            return _mapper.Map<UserResponse>(user);
        }

        public async Task<UserResponse> BlockUserAsync(long id, long currentAdminId)
        {
            if (id == currentAdminId)
                throw new BadRequestException("Блокировать себя - это плохая идея!");

            var user = await _userRepo.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("Пользователь не найден");

            user.Enabled = false;

            var updated = await _userRepo.UpdateAsync(user);

            if (updated == null)
                throw new NotFoundException("Пользователь не найден");

            return _mapper.Map<UserResponse>(updated);
        }

        public async Task<UserResponse> UnblockUserAsync(long id)
        {
            var user = await _userRepo.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("Пользователь не найден");

            user.Enabled = true;

            var updated = await _userRepo.UpdateAsync(user);

            if (updated == null)
                throw new NotFoundException("Пользователь не найден");

            return _mapper.Map<UserResponse>(updated);
        }

        public async Task<UserResponse> UpdateUserAsync(long id, UpdateUserRequest request, long currentAdminId)
        {
            if (id == currentAdminId && request.Enabled == false)
                throw new BadRequestException("Ать, отключать себя тоже плохая идея!");

            var user = await _userRepo.GetByIdAsync(id);

            if (user == null)
                throw new NotFoundException("Пользователь не найден");

            user.Enabled = request.Enabled;

            var updated = await _userRepo.UpdateAsync(user);

            if (updated == null)
                throw new NotFoundException("Пользователь не найден");

            return _mapper.Map<UserResponse>(updated);
        }

        public async Task DeleteUserAsync(long id, long currentAdminId)
        {
            if (id == currentAdminId)
                throw new BadRequestException("Удалять себя - это ОЧЕНЬ плохая идея!");

            var deleted = await _userRepo.DeleteAsync(id);

            if (!deleted)
                throw new NotFoundException("Пользователь не найден");
        }
    }
}