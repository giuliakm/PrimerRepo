using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUTN.Entidades;

[Route("api/[controller]")]
[ApiController]
public class FacturasController : ControllerBase
{
    private readonly AppUTNAPIContext _context;
    public FacturasController(AppUTNAPIContext context)
    {
        _context = context;
    }

    // GET: api/Factura
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Factura>>> GetFacturas()
    {
        var facturas = await _context.Facturas
            .Include(f => f.Cliente)
            .Include(f => f.Proveedor)
            .Include(f => f.FacturaDetalles)
            .ThenInclude(fd => fd.Producto)
            .ToListAsync();

        return facturas;
    }


    // GET: api/Factura/5
    [HttpGet("{id}")]
    //public async Task<ActionResult<Factura>> GetFactura(int id)
    //{
    //    // devolver los datos
    //    var factura = await 
    //        _context
    //        .Facturas
    //        .Where(f => f.Id == id) // expresion lamda para filtarr por id se comone de unparametro o lista de parametros (f,g) 
    //        .Include(f => f.Cliente) // Include the related Cliente entity
    //        .Include(f => f.Proveedor) // Include the related Proveedor entity
    //        .Include(f => f.FacturaDetalles)
    //        .ToListAsync();

    //    if (factura == null || factura.Count == 0)
    //    {
    //        return NotFound();
    //    }

    //    return factura[0];
    //}

    public async Task<ActionResult<Factura>> GetFactura(int id)
    {
        var factura = await _context.Facturas
            .Where(f => f.Id == id)
            .Include(f => f.Cliente)
            .Include(f => f.Proveedor)
            .Include(f => f.FacturaDetalles)
            .ThenInclude(fd => fd.Producto) // Incluye tambien el Prodcto dentro dle detalle_factura
            .FirstOrDefaultAsync();

        if (factura == null)
        {
            return NotFound();
        }

        return factura;
    }



    // PUT: api/Factura/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutFactura(int? id, Factura factura)
    {
        if (id != factura.Id)
        {
            return BadRequest();
        }

        _context.Entry(factura).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!FacturaExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Factura
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Factura>> PostFactura(Factura factura)
    {
        _context.Facturas.Add(factura);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetFactura", new { id = factura.Id }, factura);
    }

    // DELETE: api/Factura/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteFactura(int? id)
    {
        var factura = await _context.Facturas.FindAsync(id);
        if (factura == null)
        {
            return NotFound();
        }

        _context.Facturas.Remove(factura);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool FacturaExists(int? id)
    {
        return _context.Facturas.Any(e => e.Id == id);
    }
}
