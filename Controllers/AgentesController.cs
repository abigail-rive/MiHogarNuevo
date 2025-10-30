// Controllers/AgentesController.cs//
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiHogarNuevo.Data;
using MiHogarNuevo.Models;

namespace MiHogarNuevo.Controllers
{
    public class AgentesController : Controller
    {
        private readonly MiHogarContext _context;

        public AgentesController(MiHogarContext context)
        {
            _context = context;
        }

        // GET: Agentes
        public async Task<IActionResult> Index()
        {
            var miHogarContext = _context.Agentes.Include(a => a.Usuario);
            return View(await miHogarContext.ToListAsync());
        }

        // GET: Agentes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agente = await _context.Agentes
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.ID_Agente == id);
            if (agente == null)
            {
                return NotFound();
            }

            return View(agente);
        }

        // GET: Agentes/Create
        public IActionResult Create()
        {
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Apellido");
            return View();
        }

        // POST: Agentes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID_Agente,Licencia,Fecha_Registro,Nota,ID_Usuario")] Agente agente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(agente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Apellido", agente.ID_Usuario);
            return View(agente);
        }

        // GET: Agentes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agente = await _context.Agentes.FindAsync(id);
            if (agente == null)
            {
                return NotFound();
            }
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Apellido", agente.ID_Usuario);
            return View(agente);
        }

        // POST: Agentes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID_Agente,Licencia,Fecha_Registro,Nota,ID_Usuario")] Agente agente)
        {
            if (id != agente.ID_Agente)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(agente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AgenteExists(agente.ID_Agente))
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
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Apellido", agente.ID_Usuario);
            return View(agente);
        }

        // GET: Agentes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var agente = await _context.Agentes
                .Include(a => a.Usuario)
                .FirstOrDefaultAsync(m => m.ID_Agente == id);
            if (agente == null)
            {
                return NotFound();
            }

            return View(agente);
        }

        // POST: Agentes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agente = await _context.Agentes.FindAsync(id);
            if (agente != null)
            {
                _context.Agentes.Remove(agente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AgenteExists(int id)
        {
            return _context.Agentes.Any(e => e.ID_Agente == id);
        }
    }
}
