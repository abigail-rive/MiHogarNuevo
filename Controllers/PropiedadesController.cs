//Controllers/PropiedadesController.cs//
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
    public class PropiedadesController : Controller
    {
        private readonly MiHogarContext _context;

        public PropiedadesController(MiHogarContext context)
        {
            _context = context;
        }

        // GET: Propiedades
        public async Task<IActionResult> Index(decimal? precioMin, decimal? precioMax, decimal? areaMin)
        {
            var propiedades = _context.Propiedades
                .Include(p => p.TipoPropiedad)
                .Include(p => p.EstadoPropiedad)
                .OrderBy(p => p.Precio) // Orden por precio ascendente
                .AsQueryable();

            if (precioMin.HasValue)
                propiedades = propiedades.Where(p => p.Precio >= precioMin.Value);
            if (precioMax.HasValue)
                propiedades = propiedades.Where(p => p.Precio <= precioMax.Value);
            if (areaMin.HasValue)
                propiedades = propiedades.Where(p => p.Area >= areaMin.Value);

            return View(await propiedades.ToListAsync());
        }

        // GET: Propiedades/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var propiedad = await _context.Propiedades
                .FirstOrDefaultAsync(m => m.ID_Propiedad == id);
            if (propiedad == null)
            {
                return NotFound();
            }

            return View(propiedad);
        }

        // GET: Propiedades/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Propiedades/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID_Propiedad,Titulo,Descripcion,Precio,Moneda,Area,Numero_Habitaciones,Numero_Banos,Parqueos,Fecha_Construccion,ID_TipoPropiedad,ID_EstadoPropiedad,ID_Direccion,Creado_Por,ID_Agente,Publicada_En,Creado_En,Actualizado_En")] Propiedad propiedad)
        {
            if (ModelState.IsValid)
            {
                _context.Add(propiedad);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(propiedad);
        }

        // GET: Propiedades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var propiedad = await _context.Propiedades.FindAsync(id);
            if (propiedad == null)
            {
                return NotFound();
            }
            return View(propiedad);
        }

        // POST: Propiedades/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID_Propiedad,Titulo,Descripcion,Precio,Moneda,Area,Numero_Habitaciones,Numero_Banos,Parqueos,Fecha_Construccion,ID_TipoPropiedad,ID_EstadoPropiedad,ID_Direccion,Creado_Por,ID_Agente,Publicada_En,Creado_En,Actualizado_En")] Propiedad propiedad)
        {
            if (id != propiedad.ID_Propiedad)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(propiedad);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PropiedadExists(propiedad.ID_Propiedad))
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
            return View(propiedad);
        }

        // GET: Propiedades/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var propiedad = await _context.Propiedades
                .FirstOrDefaultAsync(m => m.ID_Propiedad == id);
            if (propiedad == null)
            {
                return NotFound();
            }

            return View(propiedad);
        }

        // POST: Propiedades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var propiedad = await _context.Propiedades.FindAsync(id);
            if (propiedad != null)
            {
                _context.Propiedades.Remove(propiedad);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PropiedadExists(int id)
        {
            return _context.Propiedades.Any(e => e.ID_Propiedad == id);
        }
    }
}