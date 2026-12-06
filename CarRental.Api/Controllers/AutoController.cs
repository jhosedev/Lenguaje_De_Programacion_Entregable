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
    public class AutosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AutoController(AppDbContext context)
        {
            _context = context;
        }
        private bool IsValidYear(int año)
        {
            int currentYear = DateTime.Now.Year;
            return año >= currentYear - 5;
        }
        private AutoDto ToDto(Auto Auto) => new AutoDto
        {
            Id = Auto.Id,
            Marca = Auto.Marca,
            Modelo = Auto.Modelo,
            Precio = Auto.Precio,
            año = Auto.año
        };

        private AutoDto ToEntity(AutoDto dto) => new Auto
        {
            Id = dto.Id,
            Marca = dto.Marca,
            Modelo = dto.Modelo,
            Precio = dto.Precio,
            año = dto.año
        };

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CarDto>>> GetAuto()
        {
            var Auto = await _context.Auto.ToListAsync();
            return Auto.Select(ToDto).ToList();
        }

        
        [HttpGet("{id}")]
        public async Task<ActionResult<AutoDto>> GetAuto(int id)
        {
            var Auto = await _context.Auto.FindAsync(id);
            if (Auto == null)
                return NotFound();

            return ToDto(Auto);
        }

        
        [HttpPost]
        public async Task<ActionResult<CarDto>> CreateAuto(AutoDto AutoDto)
        {
            if (!IsValidYear(AutoDto.año))
                return BadRequest("The car cannot be older than 5 years.");

            var Auto = ToEntity(AutoDto);
            _context.Auto.Add(Auto);
            await _context.SaveChangesAsync();

            AutoDto.Id = Auto.Id;
            return CreatedAtAction(nameof(GetAuto), new { id = Auto.Id }, AutoDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuto(int id, AutoDto AutoDto)
        {
            if (id != AutoDto.Id)
                return BadRequest();

            if (!IsValidYear(AutoDto.año))
                return BadRequest("El coche no puede tener más de 5 años de antigüedad.");

            var Auto = await _context.Auto.FindAsync(id);
            if (Auto == null)
                return NotFound();

            Auto.Marca = AutoDto.Marca;
            Auto.Modelo = AutoDto.Modelo;
            Auto.Precio = AutoDto.Precio;
            Auto.año = AutoDto.año;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuto(int id)
        {
            var Auto = await _context.Auto.FindAsync(id);
            if (Auto == null)
                return NotFound();

            _context.Auto.Remove(Auto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}