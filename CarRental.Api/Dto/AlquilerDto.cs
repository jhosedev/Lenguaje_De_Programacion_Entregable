using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CarRental.Api.Dto
{
    public class RentalDto
    {
        [Required]
        public int UsuarioId { get; set; }
        [Required]
        public int AutoId { get; set; }
        [Required]
        public DateTime FechaDeInicio { get; set; }
        [Required]
        public DateTime FechaDeFin { get; set; }
    }
}