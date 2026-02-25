using BLL.Models.Dtos;
using BLL.Models.Forms;
using DAL.Entities;
using DAL.Interfaces;
using ToolBox.Models.Exceptions;

namespace BLL.Services
{
    public class AuthService(IRoleRepository roleRepository, IUserRepository userRepository, TokenService tokenService)
    {
        public async Task<Guid> RegisterAsync(RegisterForm form)
        {
            RoleEntity? role = await roleRepository.GetRoleByNameAsync(form.RoleName!) ?? throw new AuthException($"Le rôle '{form.RoleName}' n'existe pas.");
            
            UserEntity? user = await userRepository.GetUserByEmailAsync(form.Email!);

            if (user is not null)
                throw new AuthException($"L'email lest déjà utilisé.");

            UserEntity newUser = new()
            {
                Id = Guid.NewGuid(),
                Email = form.Email,
                RoleId = role.Id,
                Password = BCrypt.Net.BCrypt.HashPassword(form.Password, workFactor: 12)
            };

            return await userRepository.CreateUserAsync(newUser);
        }

        public async Task<LoginDTO?> LoginAsync(LoginForm form)
        {
            (UserEntity user, RoleEntity role) = await userRepository.GetUserWithRoleByEmailAsync(form.Email!);

            if (user is null || !BCrypt.Net.BCrypt.Verify(form.Password, user.Password)) 
                throw new AuthException("Email ou mot de passe invalide.");

            UserDTO userDTO = new ()
            {
                Email = user.Email!,
                Id = user.Id!,
                Role = role.Name!,
            };

            LoginDTO loginDTO = new ()
            {
                User = userDTO,
                Token = tokenService.BuildToken(user, role)
            };

            return loginDTO;
        }
    }
}
