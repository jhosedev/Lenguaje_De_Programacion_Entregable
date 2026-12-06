using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace CarRental.Api.Dto
{
    public class AutoDto
    {
        public int Id { get; set; } // Requerido para PUT
        [Required]
        public string Marca { get; set; } = string.Empty;
        [Required]
        public string Modelo { get; set; } = string.Empty;
        [Required]
        public decimal Precio { get; set; }  
        [Required]
        public int año { get; set; } // Año de fabricación
    }
}