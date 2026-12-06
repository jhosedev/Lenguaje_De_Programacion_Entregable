using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CarRental.Api.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string NombreDeUsuario { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Contraseña { get; set; } = string.Empty;

        public ICollection<Alquiler> Alquiler { get; set; } = new List<Alquiler>();
    }
}
