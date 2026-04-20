using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Wajib untuk ToListAsync()
using TaskManager.API.Data;
using TaskManager.API.Models;

namespace TaskManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductCategoryController : ControllerBase {
    private readonly AppDbContext _context;

    public ProductCategoryController(AppDbContext context) {
        _context = context;
    }

    // GET: api/ProductCategory (Ini yang dipanggil Angular buat isi dropdown)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductCategory>>> GetCategories() {
        return await _context.ProductCategories.ToListAsync();
    }
}