
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Evaluacion_Parcial_1.Models;
using Evaluacion_Parcial_1.Data;

public class ProfesorController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProfesorController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: PROFESORMODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Profesores.ToListAsync());
    }

    // GET: PROFESORMODELS/Details/5
    public async Task<IActionResult> Details(int? profesorid)
    {
        if (profesorid == null)
        {
            return NotFound();
        }

        var profesormodel = await _context.Profesores
            .FirstOrDefaultAsync(m => m.ProfesorId == profesorid);
        if (profesormodel == null)
        {
            return NotFound();
        }

        return View(profesormodel);
    }

    // GET: PROFESORMODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: PROFESORMODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProfesorId,Nombre,Apellido,Especialidad,Email,Asignaciones")] ProfesorModel profesormodel)
    {
        if (ModelState.IsValid)
        {
            _context.Add(profesormodel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(profesormodel);
    }

    // GET: PROFESORMODELS/Edit/5
    public async Task<IActionResult> Edit(int? profesorid)
    {
        if (profesorid == null)
        {
            return NotFound();
        }

        var profesormodel = await _context.Profesores.FindAsync(profesorid);
        if (profesormodel == null)
        {
            return NotFound();
        }
        return View(profesormodel);
    }

    // POST: PROFESORMODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? profesorid, [Bind("ProfesorId,Nombre,Apellido,Especialidad,Email,Asignaciones")] ProfesorModel profesormodel)
    {
        if (profesorid != profesormodel.ProfesorId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(profesormodel);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProfesorModelExists(profesormodel.ProfesorId))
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
        return View(profesormodel);
    }

    // GET: PROFESORMODELS/Delete/5
    public async Task<IActionResult> Delete(int? profesorid)
    {
        if (profesorid == null)
        {
            return NotFound();
        }

        var profesormodel = await _context.Profesores
            .FirstOrDefaultAsync(m => m.ProfesorId == profesorid);
        if (profesormodel == null)
        {
            return NotFound();
        }

        return View(profesormodel);
    }

    // POST: PROFESORMODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? profesorid)
    {
        var profesormodel = await _context.Profesores.FindAsync(profesorid);
        if (profesormodel != null)
        {
            _context.Profesores.Remove(profesormodel);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ProfesorModelExists(int? profesorid)
    {
        return _context.Profesores.Any(e => e.ProfesorId == profesorid);
    }
}
