using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IUserRepository
    {
        Task<(UserEntity, RoleEntity)> GetUserWithRoleByEmailAsync(string email);

        Task<UserEntity?> GetUserByEmailAsync(string email);
        Task<Guid> CreateUserAsync(UserEntity user);
    }
}
