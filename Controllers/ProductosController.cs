using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Aplicacion.Models;
using MVC_Aplicacion.Data;

public class ProductosController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductosController(ApplicationDbContext context)
    {
        _context = context;
    }

 
    public async Task<IActionResult> Index()
    {
        return View(await _context.TBLPRODUCTOS.ToListAsync());
    }

   
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.TBLPRODUCTOS
            .FirstOrDefaultAsync(m => m.IdProducto == id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    
    public IActionResult Create()
    {
        return View();
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("IdProducto,Nombre,Precio,Stock")] Producto producto)
    {
        if (ModelState.IsValid)
        {
            _context.Add(producto);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(producto);
    }

    
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.TBLPRODUCTOS.FindAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("IdProducto,Nombre,Precio,Stock")] Producto producto)
    {
        if (id != producto.IdProducto)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(producto);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(producto.IdProducto))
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

        return View(producto);
    }

    
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.TBLPRODUCTOS
            .FirstOrDefaultAsync(m => m.IdProducto == id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.TBLPRODUCTOS.FindAsync(id);

        if (producto != null)
        {
            _context.TBLPRODUCTOS.Remove(producto);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool ProductoExists(int id)
    {
        return _context.TBLPRODUCTOS.Any(e => e.IdProducto == id);
    }
}