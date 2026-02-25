using DAL.Entities;

namespace DAL.Interfaces
{
    public interface IRoleRepository
    {
        Task<RoleEntity?> GetRoleByNameAsync(string name);
    }
}
