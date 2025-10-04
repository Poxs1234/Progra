using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Parcial.Models
{
    public class Curso
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es requerido")]
        [StringLength(10, ErrorMessage = "El código no puede exceder 10 caracteres")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Los créditos deben ser entre 1 y 10")]
        public int Creditos { get; set; }

        [Display(Name = "Cupo Máximo")]
        [Range(1, 100, ErrorMessage = "El cupo máximo debe ser entre 1 y 100")]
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

        // Validación personalizada para horarios
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (HorarioInicio >= HorarioFin)
            {
                yield return new ValidationResult(
                    "El horario de fin debe ser posterior al horario de inicio",
                    new[] { nameof(HorarioFin) });
            }
        }
    }
}