using Microsoft.AspNetCore.Identity;

namespace Parcial.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Puedes agregar propiedades personalizadas aquí si las necesitas
        public string? NombreCompleto { get; set; }
        
        // Navigation property
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}