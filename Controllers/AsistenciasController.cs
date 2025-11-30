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
    public class AsistenciasController : Controller
    {
        private readonly CiempiesDbContext _context;

        public AsistenciasController(CiempiesDbContext context)
        {
            _context = context;
        }

        // GET: Asistencias
        public async Task<IActionResult> Index()
        {
            var ciempiesDbContext = _context.Asistencias.Include(a => a.FkColegioNavigation).Include(a => a.FkEstudianteNavigation).Include(a => a.FkMonitorNavigation);
            return View(await ciempiesDbContext.ToListAsync());
        }

        // GET: Asistencias/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asistencia = await _context.Asistencias
                .Include(a => a.FkColegioNavigation)
                .Include(a => a.FkEstudianteNavigation)
                .Include(a => a.FkMonitorNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (asistencia == null)
            {
                return NotFound();
            }

            return View(asistencia);
        }

        // GET: Asistencias/Create
        public IActionResult Create()
        {
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id");
            ViewData["FkEstudiante"] = new SelectList(_context.Estudiantes, "Id", "Id");
            ViewData["FkMonitor"] = new SelectList(_context.Monitores, "Id", "Id");
            return View();
        }

        // POST: Asistencias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FkEstudiante,FkColegio,Fecha,HoraRegistro,TipoRecorrido,EstadoAsistencia,Observaciones,FkMonitor")] Asistencia asistencia)
        {
            if (ModelState.IsValid)
            {
                _context.Add(asistencia);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id", asistencia.FkColegio);
            ViewData["FkEstudiante"] = new SelectList(_context.Estudiantes, "Id", "Id", asistencia.FkEstudiante);
            ViewData["FkMonitor"] = new SelectList(_context.Monitores, "Id", "Id", asistencia.FkMonitor);
            return View(asistencia);
        }

        // GET: Asistencias/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asistencia = await _context.Asistencias.FindAsync(id);
            if (asistencia == null)
            {
                return NotFound();
            }
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id", asistencia.FkColegio);
            ViewData["FkEstudiante"] = new SelectList(_context.Estudiantes, "Id", "Id", asistencia.FkEstudiante);
            ViewData["FkMonitor"] = new SelectList(_context.Monitores, "Id", "Id", asistencia.FkMonitor);
            return View(asistencia);
        }

        // POST: Asistencias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,FkEstudiante,FkColegio,Fecha,HoraRegistro,TipoRecorrido,EstadoAsistencia,Observaciones,FkMonitor")] Asistencia asistencia)
        {
            if (id != asistencia.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asistencia);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AsistenciaExists(asistencia.Id))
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
            ViewData["FkColegio"] = new SelectList(_context.Colegios, "Id", "Id", asistencia.FkColegio);
            ViewData["FkEstudiante"] = new SelectList(_context.Estudiantes, "Id", "Id", asistencia.FkEstudiante);
            ViewData["FkMonitor"] = new SelectList(_context.Monitores, "Id", "Id", asistencia.FkMonitor);
            return View(asistencia);
        }

        // GET: Asistencias/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var asistencia = await _context.Asistencias
                .Include(a => a.FkColegioNavigation)
                .Include(a => a.FkEstudianteNavigation)
                .Include(a => a.FkMonitorNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (asistencia == null)
            {
                return NotFound();
            }

            return View(asistencia);
        }

        // POST: Asistencias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var asistencia = await _context.Asistencias.FindAsync(id);
            if (asistencia != null)
            {
                _context.Asistencias.Remove(asistencia);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AsistenciaExists(long id)
        {
            return _context.Asistencias.Any(e => e.Id == id);
        }
    }
}
