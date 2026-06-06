
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evaluacion_Parcial_1.Models;
using Evaluacion_Parcial_1.Data;

public class AsignacionClaseController : Controller
{
    private readonly ApplicationDbContext _context;

    public AsignacionClaseController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ASIGNACIONCLASEMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.AsignacionesClases.ToListAsync());
    }

    // GET: ASIGNACIONCLASEMODELS/Details/5
    public async Task<IActionResult> Details(int? asignacionid)
    {
        if (asignacionid == null)
        {
            return NotFound();
        }

        var asignacionclasemodel = await _context.AsignacionesClases
            .FirstOrDefaultAsync(m => m.AsignacionId == asignacionid);
        if (asignacionclasemodel == null)
        {
            return NotFound();
        }

        return View(asignacionclasemodel);
    }

    // GET: ASIGNACIONCLASEMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ASIGNACIONCLASEMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AsignacionId,ProfesorId,Profesor,ClaseId,Clase")] AsignacionClaseModel asignacionclasemodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(asignacionclasemodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(asignacionclasemodel);
    }

    // GET: ASIGNACIONCLASEMODELS/Edit/5
    public async Task<IActionResult> Edit(int? asignacionid)
    {
        if (asignacionid == null)
        {
            return NotFound();
        }

        var asignacionclasemodel = await _context.AsignacionesClases.FindAsync(asignacionid);
        if (asignacionclasemodel == null)
        {
            return NotFound();
        }
        return View(asignacionclasemodel);
    }

    // POST: ASIGNACIONCLASEMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? asignacionid, [Bind("AsignacionId,ProfesorId,Profesor,ClaseId,Clase")] AsignacionClaseModel asignacionclasemodel)
    {
        if (asignacionid != asignacionclasemodel.AsignacionId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(asignacionclasemodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AsignacionClaseModelExists(asignacionclasemodel.AsignacionId))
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
        return View(asignacionclasemodel);
    }

    // GET: ASIGNACIONCLASEMODELS/Delete/5
    public async Task<IActionResult> Delete(int? asignacionid)
    {
        if (asignacionid == null)
        {
            return NotFound();
        }

        var asignacionclasemodel = await _context.AsignacionesClases
            .FirstOrDefaultAsync(m => m.AsignacionId == asignacionid);
        if (asignacionclasemodel == null)
        {
            return NotFound();
        }

        return View(asignacionclasemodel);
    }

    // POST: ASIGNACIONCLASEMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? asignacionid)
    {
        var asignacionclasemodel = await _context.AsignacionesClases.FindAsync(asignacionid);
        if (asignacionclasemodel != null)
        {
            _context.AsignacionesClases.Remove(asignacionclasemodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AsignacionClaseModelExists(int? asignacionid)
    {
        return _context.AsignacionesClases.Any(e => e.AsignacionId == asignacionid);
    }
}
