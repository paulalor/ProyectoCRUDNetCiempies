using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EjemploBD.Models;

namespace EjemploBD.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly CiempiesDbContext _context;

        public EstudiantesController(CiempiesDbContext context)
        {
            _context = context;
        }

        // GET: Estudiantes
        public async Task<IActionResult> Index()
        {
            var ciempiesDbContext = _context.Estudiantes.Include(e => e.FkColegioNavigation).Include(e => e.FkJornadaNavigation).Include(e => e.FkRutaNavigation);
            return View(await ciempiesDbContext.ToListAsync());
        }

        // GET: Estudiantes/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .Include(e => e.FkColegioNavigation)
                .Include(e => e.FkJornadaNavigation)
                .Include(e => e.FkRutaNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // GET: Estudiantes/Create
        public IActionResult Create()
        {
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id");
            ViewData["FkJornada"] = new SelectList(_context.Jornadas, "Id", "Id");
            ViewData["FkRuta"] = new SelectList(_context.Rutas, "Id", "Id");
            return View();
        }

        // POST: Estudiantes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,TipoId,NumId,PrimerNombre,SegundoNombre,PrimerApellido,SegundoApellido,FechaNacimiento,Sexo,Direccion,Curso,Eps,Discapacidad,Etnia,NombreAcudiente,TelefonoAcudiente,DireccionAcudiente,EmailAcudiente,FkColegio,FkJornada,FkRuta,FechaInscripcion,EstadoInscripcion,ObservacionesInscripcion,FechaRegistro,Activo")] Estudiante estudiante)
        {
            if (ModelState.IsValid)
            {
                _context.Add(estudiante);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id", estudiante.FkColegio);
            ViewData["FkJornada"] = new SelectList(_context.Jornadas, "Id", "Id", estudiante.FkJornada);
            ViewData["FkRuta"] = new SelectList(_context.Rutas, "Id", "Id", estudiante.FkRuta);
            return View(estudiante);
        }

        // GET: Estudiantes/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null)
            {
                return NotFound();
            }
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id", estudiante.FkColegio);
            ViewData["FkJornada"] = new SelectList(_context.Jornadas, "Id", "Id", estudiante.FkJornada);
            ViewData["FkRuta"] = new SelectList(_context.Rutas, "Id", "Id", estudiante.FkRuta);
            return View(estudiante);
        }

        // POST: Estudiantes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,TipoId,NumId,PrimerNombre,SegundoNombre,PrimerApellido,SegundoApellido,FechaNacimiento,Sexo,Direccion,Curso,Eps,Discapacidad,Etnia,NombreAcudiente,TelefonoAcudiente,DireccionAcudiente,EmailAcudiente,FkColegio,FkJornada,FkRuta,FechaInscripcion,EstadoInscripcion,ObservacionesInscripcion,FechaRegistro,Activo")] Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estudiante);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstudianteExists(estudiante.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id", estudiante.FkColegio);
            ViewData["FkJornada"] = new SelectList(_context.Jornadas, "Id", "Id", estudiante.FkJornada);
            ViewData["FkRuta"] = new SelectList(_context.Rutas, "Id", "Id", estudiante.FkRuta);
            return View(estudiante);
        }

        // GET: Estudiantes/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estudiante = await _context.Estudiantes
                .Include(e => e.FkColegioNavigation)
                .Include(e => e.FkJornadaNavigation)
                .Include(e => e.FkRutaNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (estudiante == null)
            {
                return NotFound();
            }

            return View(estudiante);
        }

        // POST: Estudiantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EstudianteExists(long id)
        {
            return _context.Estudiantes.Any(e => e.Id == id);
        }
    }
}
