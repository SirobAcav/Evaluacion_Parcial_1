
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evaluacion_Parcial_1.Models;
using Evaluacion_Parcial_1.Data;

public class ClaseController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClaseController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CLASEMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Clases.ToListAsync());
    }

    // GET: CLASEMODELS/Details/5
    public async Task<IActionResult> Details(int? claseid)
    {
        if (claseid == null)
        {
            return NotFound();
        }

        var clasemodel = await _context.Clases
            .FirstOrDefaultAsync(m => m.ClaseId == claseid);
        if (clasemodel == null)
        {
            return NotFound();
        }

        return View(clasemodel);
    }

    // GET: CLASEMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CLASEMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ClaseId,NombreClase,Estudiantes,Asignaciones")] ClaseModel clasemodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(clasemodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(clasemodel);
    }

    // GET: CLASEMODELS/Edit/5
    public async Task<IActionResult> Edit(int? claseid)
    {
        if (claseid == null)
        {
            return NotFound();
        }

        var clasemodel = await _context.Clases.FindAsync(claseid);
        if (clasemodel == null)
        {
            return NotFound();
        }
        return View(clasemodel);
    }

    // POST: CLASEMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? claseid, [Bind("ClaseId,NombreClase,Estudiantes,Asignaciones")] ClaseModel clasemodel)
    {
        if (claseid != clasemodel.ClaseId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(clasemodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ClaseModelExists(clasemodel.ClaseId))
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
        return View(clasemodel);
    }

    // GET: CLASEMODELS/Delete/5
    public async Task<IActionResult> Delete(int? claseid)
    {
        if (claseid == null)
        {
            return NotFound();
        }

        var clasemodel = await _context.Clases
            .FirstOrDefaultAsync(m => m.ClaseId == claseid);
        if (clasemodel == null)
        {
            return NotFound();
        }

        return View(clasemodel);
    }

    // POST: CLASEMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? claseid)
    {
        var clasemodel = await _context.Clases.FindAsync(claseid);
        if (clasemodel != null)
        {
            _context.Clases.Remove(clasemodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ClaseModelExists(int? claseid)
    {
        return _context.Clases.Any(e => e.ClaseId == claseid);
    }
}
