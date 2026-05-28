
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Aplicacion.Models;
using MVC_Aplicacion.Data;

public class EmpleadoController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmpleadoController(ApplicationDbContext context)
    {
        _context = context;
    }

    
    public async Task<IActionResult> Index()
    {
        return View(await _context.TBLEMPLEADO.ToListAsync());
    }

   
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.TBLEMPLEADO
            .FirstOrDefaultAsync(m => m.IdEmpleado == id);

        if (empleado == null)
        {
            return NotFound();
        }

        return View(empleado);
    }

   
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdEmpleado,Nombre,Cargo,Salario")] Empleado empleado)
    {
        if (ModelState.IsValid)
        {
            _context.Add(empleado);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(empleado);
    }

    
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.TBLEMPLEADO.FindAsync(id);

        if (empleado == null)
        {
            return NotFound();
        }

        return View(empleado);
    }

   
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("IdEmpleado,Nombre,Cargo,Salario")] Empleado empleado)
    {
        if (id != empleado.IdEmpleado)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(empleado);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmpleadoExists(empleado.IdEmpleado))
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

        return View(empleado);
    }

   
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.TBLEMPLEADO
            .FirstOrDefaultAsync(m => m.IdEmpleado == id);

        if (empleado == null)
        {
            return NotFound();
        }

        return View(empleado);
    }

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var empleado = await _context.TBLEMPLEADO.FindAsync(id);

        if (empleado != null)
        {
            _context.TBLEMPLEADO.Remove(empleado);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool EmpleadoExists(int id)
    {
        return _context.TBLEMPLEADO.Any(e => e.IdEmpleado == id);
    }
}