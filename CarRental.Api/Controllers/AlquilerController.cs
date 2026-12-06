using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Api.Data;
using CarRental.Api.Dto;
using CarRental.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlquilerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AlquileresController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CrearAlquiler([FromBody] AlquilerDto alquilerDto)
        {
            if (alquilerDto.FechaInicio >= alquilerDto.FechaFin)
                return BadRequest("Período de alquiler inválido.");

            var auto = await _context.Auto.FindAsync(alquilerDto.AutoId);
            if (auto == null)
                return NotFound("Auto no encontrado.");

            // Verificar disponibilidad
            bool autoDisponible = !await _context.Alquiler.AnyAsync(a =>
                a.AutoId == alquilerDto.AutoId &&
                (
                    (alquilerDto.FechaInicio >= a.FechaInicio && alquilerDto.FechaInicio < a.FechaFin) ||
                    (alquilerDto.FechaFin > a.FechaInicio && alquilerDto.FechaFin <= a.FechaFin) ||
                    (alquilerDto.FechaInicio <= a.FechaInicio && alquilerDto.FechaFin >= a.FechaFin)
                ));

            if (!autoDisponible)
                return Conflict("El auto no está disponible para el período seleccionado.");

            var totalDias = (alquilerDto.FechaFin - alquilerDto.FechaInicio).Days;
            if (totalDias <= 0)
                return BadRequest("El alquiler debe ser de al menos un día.");

            var precioTotal = totalDias * auto.Precio;

            var alquiler = new Alquiler
            {
                UsuarioId = alquilerDto.UsuarioId,
                AutoId = alquilerDto.AutoId,
                FechaInicio = alquilerDto.FechaInicio,
                FechaFin = alquilerDto.FechaFin,
                Precio = precioTotal
            };

            _context.Alquiler.Add(alquiler);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                alquiler.Id,
                PrecioTotal = precioTotal
            });
        }
    }
}
