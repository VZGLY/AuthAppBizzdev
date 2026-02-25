
using DAL.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ToolBox.Models.Environment;

namespace BLL.Services
{
    public class TokenService(EnvironmentSettings env)
    {
        public string BuildToken(UserEntity user, RoleEntity role)
        {
            Claim[] claims =
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, role.Name!),
                new Claim(ClaimTypes.Email, user.Email!),
            ];

            SymmetricSecurityKey securityKey = new (Encoding.UTF8.GetBytes(env.Token!.Secret!));
            SigningCredentials credentials = new (securityKey, SecurityAlgorithms.HmacSha256Signature);
            JwtSecurityToken tokenDescriptor = new (
                env.Token.Issuer,
                env.Token.Issuer,
                claims, expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }
    }
}
