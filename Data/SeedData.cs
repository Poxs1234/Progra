using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Parcial.Models;

namespace Parcial.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Crear roles
                var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                string[] roleNames = { "Administrator", "Coordinador", "Estudiante" };

                foreach (var roleName in roleNames)
                {
                    var roleExist = await roleManager.RoleExistsAsync(roleName);
                    if (!roleExist)
                    {
                        await roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }

                // Crear usuario coordinador - usar IdentityUser
                var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
                string coordinadorEmail = "coordinador@sistema.com";
                string coordinadorPassword = "Coordinador123!";

                var coordinadorUser = await userManager.FindByEmailAsync(coordinadorEmail);
                if (coordinadorUser == null)
                {
                    coordinadorUser = new IdentityUser
                    {
                        UserName = coordinadorEmail,
                        Email = coordinadorEmail,
                        EmailConfirmed = true
                    };
                    
                    await userManager.CreateAsync(coordinadorUser, coordinadorPassword);
                    await userManager.AddToRoleAsync(coordinadorUser, "Coordinador");
                }

                // Crear cursos iniciales si no existen
                if (!context.Cursos.Any())
                {
                    context.Cursos.AddRange(
                        new Curso
                        {
                            Codigo = "MAT101",
                            Nombre = "Matemáticas Básicas",
                            Creditos = 4,
                            CupoMaximo = 30,
                            HorarioInicio = new TimeSpan(8, 0, 0),
                            HorarioFin = new TimeSpan(10, 0, 0),
                            Activo = true
                        },
                        new Curso
                        {
                            Codigo = "PROG201",
                            Nombre = "Programación I",
                            Creditos = 5,
                            CupoMaximo = 25,
                            HorarioInicio = new TimeSpan(10, 0, 0),
                            HorarioFin = new TimeSpan(12, 0, 0),
                            Activo = true
                        },
                        new Curso
                        {
                            Codigo = "FIS301",
                            Nombre = "Física General",
                            Creditos = 4,
                            CupoMaximo = 35,
                            HorarioInicio = new TimeSpan(14, 0, 0),
                            HorarioFin = new TimeSpan(16, 0, 0),
                            Activo = true
                        }
                    );
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}