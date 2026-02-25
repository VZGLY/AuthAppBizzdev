using DAL.Entities;
using DAL.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using ToolBox.Models.Environment;

namespace DAL.Repositories
{
    public class UserRepository(EnvironmentSettings env) : IUserRepository
    {
        public async Task<(UserEntity, RoleEntity)> GetUserWithRoleByEmailAsync(string email)
        {
            using SqlConnection connection = new(env.ConnectionStrings!.SqlServer);
            const string query = @"
                SELECT u.*, r.* FROM Users u 
                INNER JOIN Roles r ON u.role_id = r.id 
                WHERE u.email = @email";

            IEnumerable<(UserEntity, RoleEntity)> result = await connection.QueryAsync<UserEntity, RoleEntity, (UserEntity, RoleEntity)>(
                query,
                (user, role) => (user, role),
                new { email },
                splitOn: "id"
            );

            return result.FirstOrDefault();
        }

        public async Task<Guid> CreateUserAsync(UserEntity user)
        {
            using SqlConnection connection = new (env.ConnectionStrings!.SqlServer);
            const string query = @"
                INSERT INTO Users (id, password, email, role_id) 
                OUTPUT inserted.id 
                VALUES (@Id, @Password, @Email, @RoleId);";

            return await connection.QuerySingleAsync<Guid>(query, user);
        }

        public async Task<UserEntity?> GetUserByEmailAsync(string email)
        {
            using SqlConnection connection = new (env.ConnectionStrings!.SqlServer);
            
            const string query = @"
            SELECT * FROM Users u 
            WHERE u.email = @email";

            return await connection.QueryFirstOrDefaultAsync<UserEntity>(
                query,
                new { email }
            );
            
        }
    }
}
