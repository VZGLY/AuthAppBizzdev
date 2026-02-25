namespace BLL.Models.Dtos
{
    public class LoginDTO
    {
        public UserDTO? User { get; set; }

        public string? Token { get; set; }
    }
}
