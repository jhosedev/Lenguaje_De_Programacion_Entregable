using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Api.Data;
using CarRental.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Api
{
    public static class SeedData
    {
        public static void Initialize(this IApplicationBuilder app)
        {

            using var scope = app.ApplicationServices.CreateScope();
            using var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (context.Usuario.Any())
                return; 

            var users = new List<User>
            {
                new Usuario { NombreDeUsuario = "alice", Email = "alice@example.com" },
                new Usuario { NombreDeUsuario = "bob", Email = "bob@example.com" }
            };

            context.Usuario.AddRange(Usuario);
            context.SaveChanges();
        }
    }
}