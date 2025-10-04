using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial.Models  // ← Cambio aquí
{
    public class Curso
    {
        public int Id { get; set; }

        [Required]
        [StringLength(10)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Los créditos deben ser mayores a 0")]
        public int Creditos { get; set; }

        [Display(Name = "Cupo Máximo")]
        [Range(1, 100)]
        public int CupoMaximo { get; set; }

        [Display(Name = "Horario Inicio")]
        [DataType(DataType.Time)]
        public TimeSpan HorarioInicio { get; set; }

        [Display(Name = "Horario Fin")]
        [DataType(DataType.Time)]
        public TimeSpan HorarioFin { get; set; }

        public bool Activo { get; set; } = true;

        // Navigation property
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}