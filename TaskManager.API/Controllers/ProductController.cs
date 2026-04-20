using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.API.Data;
using TaskManager.API.Models;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductController(AppDbContext context)
    {
        _context = context;
    }

    // 1. GET ALL: api/Product
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> Get()
    {
        // UPDATE: Tambahkan .Include() agar data ProductCategory ikut terbawa
        var products = await _context.Products
            .Include(p => p.ProductCategory) 
            .ToListAsync();
            
        return Ok(products);
    }

    // 2. GET BY ID: api/Product/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {
        // UPDATE: FindAsync tidak mendukung .Include(), jadi kita pakai FirstOrDefaultAsync
        var product = await _context.Products
            .Include(p => p.ProductCategory)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (product == null) return NotFound();
        
        return Ok(product);
    }

    // 3. POST: api/Product
    [HttpPost]
    public async Task<ActionResult<Product>> Post([FromForm] Product newProduct, IFormFile? imageFile)
    {
        // Jika ada file gambar, proses penyimpanannya
        if (imageFile != null)
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Set URL gambar yang bisa diakses publik
            newProduct.ImageUrl = $"http://localhost:5114/images/{fileName}";
        }

        _context.Products.Add(newProduct);
        await _context.SaveChangesAsync();

        // Reload data agar ProductCategory ikut terbawa saat response
        await _context.Entry(newProduct).Reference(p => p.ProductCategory).LoadAsync();

        return CreatedAtAction(nameof(GetById), new { id = newProduct.Id }, newProduct);
    }

    // 4. PUT: api/Product/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Product updatedProduct)
    {
        if (id != updatedProduct.Id) return BadRequest("ID tidak cocok");

        _context.Entry(updatedProduct).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Products.Any(e => e.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    // 5. DELETE: api/Product/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}