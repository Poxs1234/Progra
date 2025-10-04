using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Parcial.Data;
using Parcial.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => 
{
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// ✅ SEED DATA - Crear cursos iniciales
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Asegurar que la base de datos esté creada
        context.Database.EnsureCreated();

        // Crear roles
        if (!await roleManager.RoleExistsAsync("Coordinador"))
            await roleManager.CreateAsync(new IdentityRole("Coordinador"));
        if (!await roleManager.RoleExistsAsync("Estudiante"))
            await roleManager.CreateAsync(new IdentityRole("Estudiante"));

        // Crear usuario coordinador
        var coordinadorEmail = "coordinador@sistema.com";
        var coordinadorUser = await userManager.FindByEmailAsync(coordinadorEmail);
        if (coordinadorUser == null)
        {
            coordinadorUser = new IdentityUser
            {
                UserName = coordinadorEmail,
                Email = coordinadorEmail,
                EmailConfirmed = true
            };
            await userManager.CreateAsync(coordinadorUser, "Coordinador123!");
            await userManager.AddToRoleAsync(coordinadorUser, "Coordinador");
        }

        // Crear cursos si no existen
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
    catch (Exception ex)
    {
        Console.WriteLine($"Error en Seed Data: {ex.Message}");
    }
}

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();