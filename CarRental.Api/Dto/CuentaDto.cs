namespace CarRental.Api.Dto
{
    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;
    }

    public class RegistroDto
    {
        public string NombreDeUsuario { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Contraseña { get; set; } = string.Empty;
    }
}
