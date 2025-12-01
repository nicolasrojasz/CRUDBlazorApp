using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CRUD.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly Data.DataContext _context;

    public ProductosController(Data.DataContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Shared.Producto>>> GetProductos()
    {
        return Ok(await _context.Productos.ToListAsync());
    }
    
    [HttpPost]
    public async Task<ActionResult<Shared.Producto>> CreateProducto(Shared.Producto producto)
    {
        try
        {
        _context.Productos.Add(producto);
        await _context.SaveChangesAsync();
        return Ok(producto);
            
        }
        catch (Exception)
        {
            
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Shared.Producto>> GetProducto(int id)
    {
        var producto =  await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound();
        }
        return Ok(producto);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult<Shared.Producto>> UpdateProducto(int id, Shared.Producto producto)
    {
        if (id != producto.Id)
        {
            return BadRequest();
        }
        try
        {
            _context.Entry(producto).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(producto);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            return StatusCode(500, ex.InnerException?.Message);
            
            throw;
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProducto(int id)
    {
        var producto = await _context.Productos.FindAsync(id);
        if (producto == null)
        {
            return NotFound(); 
        }
        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
