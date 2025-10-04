using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Parcial.Data;
using Parcial.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace parcial.Controllers
{
    [Authorize]
    public class CursosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CursosController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Cursos - Catálogo con filtros
        public async Task<IActionResult> Index(string nombreFilter, int? creditosMin, int? creditosMax, 
                                              TimeSpan? horarioInicioFilter, TimeSpan? horarioFinFilter)
        {
            var cursosQuery = _context.Cursos.Where(c => c.Activo);

            // Aplicar filtros
            if (!string.IsNullOrEmpty(nombreFilter))
            {
                cursosQuery = cursosQuery.Where(c => c.Nombre.Contains(nombreFilter) || 
                                                   c.Codigo.Contains(nombreFilter));
            }

            if (creditosMin.HasValue)
            {
                cursosQuery = cursosQuery.Where(c => c.Creditos >= creditosMin.Value);
            }

            if (creditosMax.HasValue)
            {
                cursosQuery = cursosQuery.Where(c => c.Creditos <= creditosMax.Value);
            }

            if (horarioInicioFilter.HasValue)
            {
                cursosQuery = cursosQuery.Where(c => c.HorarioInicio >= horarioInicioFilter.Value);
            }

            if (horarioFinFilter.HasValue)
            {
                cursosQuery = cursosQuery.Where(c => c.HorarioFin <= horarioFinFilter.Value);
            }

            var cursos = await cursosQuery.ToListAsync();

            var viewModel = new CursosFilterViewModel
            {
                NombreFilter = nombreFilter,
                CreditosMin = creditosMin,
                CreditosMax = creditosMax,
                HorarioInicioFilter = horarioInicioFilter,
                HorarioFinFilter = horarioFinFilter,
                Cursos = cursos
            };

            return View(viewModel);
        }

        // GET: Cursos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var curso = await _context.Cursos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (curso == null)
            {
                return NotFound();
            }

            // Verificar si el usuario ya está inscrito
            var userId = _userManager.GetUserId(User);
            var matriculaExistente = await _context.Matriculas
                .AnyAsync(m => m.CursoId == id && m.UsuarioId == userId && 
                              m.Estado != EstadoMatricula.Cancelada);

            ViewBag.YaInscrito = matriculaExistente;
            ViewBag.CuposDisponibles = await GetCuposDisponibles(id.Value);

            return View(curso);
        }

        // POST: Cursos/Inscribir/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Inscribir(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            
            // Validar que no esté ya inscrito
            var matriculaExistente = await _context.Matriculas
                .FirstOrDefaultAsync(m => m.CursoId == id && m.UsuarioId == userId && 
                                         m.Estado != EstadoMatricula.Cancelada);

            if (matriculaExistente != null)
            {
                TempData["Error"] = "Ya estás inscrito en este curso.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Validar cupos disponibles
            var cuposDisponibles = await GetCuposDisponibles(id);
            if (cuposDisponibles <= 0)
            {
                TempData["Error"] = "No hay cupos disponibles para este curso.";
                return RedirectToAction(nameof(Details), new { id });
            }

            // Crear matrícula
            var matricula = new Matricula
            {
                CursoId = id,
                UsuarioId = userId,
                FechaRegistro = DateTime.Now,
                Estado = EstadoMatricula.Pendiente
            };

            _context.Matriculas.Add(matricula);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Inscripción realizada correctamente. Estado: Pendiente";
            return RedirectToAction(nameof(Details), new { id });
        }

        private async Task<int> GetCuposDisponibles(int cursoId)
        {
            var curso = await _context.Cursos.FindAsync(cursoId);
            if (curso == null) return 0;

            var matriculasActivas = await _context.Matriculas
                .CountAsync(m => m.CursoId == cursoId && 
                                m.Estado != EstadoMatricula.Cancelada);

            return curso.CupoMaximo - matriculasActivas;
        }
    }
}