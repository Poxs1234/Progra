namespace Parcial.Models
{
    public class CursosFilterViewModel
    {
        public string? NombreFilter { get; set; }
        public int? CreditosMin { get; set; }
        public int? CreditosMax { get; set; }
        public TimeSpan? HorarioInicioFilter { get; set; }
        public TimeSpan? HorarioFinFilter { get; set; }
        public List<Curso> Cursos { get; set; } = new List<Curso>();
    }
}