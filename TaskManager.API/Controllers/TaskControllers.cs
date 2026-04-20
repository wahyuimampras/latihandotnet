using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // WAJIB untuk EntityState dan async database
using TaskManager.API.Data;          // Folder tempat AppDbContext
using TaskManager.API.Models;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    // 1. Masukkan Database Context lewat Constructor (Dependency Injection)
    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    // 2. GET: api/tasks (Ambil semua dari DB)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItem>>> Get() 
    {
        return await _context.Tasks.ToListAsync();
    }

    // 3. GET: api/tasks/5 (Ambil satu dari DB)
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetById(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    // 4. POST: api/tasks (Simpan ke DB)
    [HttpPost]
    public async Task<ActionResult<TaskItem>> Post([FromBody] TaskItem newTask)
    {
        _context.Tasks.Add(newTask);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = newTask.Id }, newTask);
    }

    // 5. PUT: api/tasks/5 (Update di DB)
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] TaskItem updatedTask)
    {
        if (id != updatedTask.Id) return BadRequest("ID tidak cocok");

        _context.Entry(updatedTask).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Tasks.Any(e => e.Id == id)) return NotFound();
            throw;
        }

        return NoContent();
    }

    // 6. DELETE: api/tasks/5 (Hapus dari DB)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}