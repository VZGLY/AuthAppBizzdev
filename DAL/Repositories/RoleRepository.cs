using DAL.Entities;
using DAL.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using ToolBox.Models.Environment;

namespace DAL.Repositories
{
    public class RoleRepository(EnvironmentSettings env) : IRoleRepository
    {
        public async Task<RoleEntity?> GetRoleByNameAsync(string name)
        {
            using SqlConnection connection = new SqlConnection(env.ConnectionStrings!.SqlServer);
            
            const string query = "SELECT * FROM Roles WHERE name = @name";

            return await connection.QueryFirstOrDefaultAsync<RoleEntity>(query, new { name });
        }
    }
}
