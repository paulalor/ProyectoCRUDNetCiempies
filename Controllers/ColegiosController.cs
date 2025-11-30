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
    public class ColegiosController : Controller
    {
        private readonly CiempiesDbContext _context;

        public ColegiosController(CiempiesDbContext context)
        {
            _context = context;
        }

        // GET: Colegios
        public async Task<IActionResult> Index()
        {
            var ciempiesDbContext = _context.Colegios.Include(c => c.FkZonaNavigation);
            return View(await ciempiesDbContext.ToListAsync());
        }

        // GET: Colegios/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var colegio = await _context.Colegios
                .Include(c => c.FkZonaNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (colegio == null)
            {
                return NotFound();
            }

            return View(colegio);
        }

        // GET: Colegios/Create
        public IActionResult Create()
        {
            ViewData["FkZona"] = new SelectList(_context.Zonas, "Id", "Id");
            return View();
        }

        // POST: Colegios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NombreColegio,FkZona,Activo")] Colegio colegio)
        {
            if (ModelState.IsValid)
            {
                _context.Add(colegio);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FkZona"] = new SelectList(_context.Zonas, "Id", "Id", colegio.FkZona);
            return View(colegio);
        }

        // GET: Colegios/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var colegio = await _context.Colegios.FindAsync(id);
            if (colegio == null)
            {
                return NotFound();
            }
            ViewData["FkZona"] = new SelectList(_context.Zonas, "Id", "Id", colegio.FkZona);
            return View(colegio);
        }

        // POST: Colegios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("Id,NombreColegio,FkZona,Activo")] Colegio colegio)
        {
            if (id != colegio.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(colegio);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ColegioExists(colegio.Id))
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
            ViewData["FkZona"] = new SelectList(_context.Zonas, "Id", "Id", colegio.FkZona);
            return View(colegio);
        }

        // GET: Colegios/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var colegio = await _context.Colegios
                .Include(c => c.FkZonaNavigation)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (colegio == null)
            {
                return NotFound();
            }

            return View(colegio);
        }

        // POST: Colegios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var colegio = await _context.Colegios.FindAsync(id);
            if (colegio != null)
            {
                _context.Colegios.Remove(colegio);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ColegioExists(long id)
        {
            return _context.Colegios.Any(e => e.Id == id);
        }
    }
}
