using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Data;
using ExpenseTracker.Models;
using Microsoft.AspNetCore.Authorization;


namespace ExpenseTracker.Controllers
{
    
    [ApiController]
    [Authorize]
    [Route("[controller]")]
    public class ExpenseRecordsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<ExpenseRecordsController> _logger;

        public ExpenseRecordsController(AppDbContext db, ILogger<ExpenseRecordsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _db.ExpenseRecords.AsNoTracking().ToListAsync();
            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _db.ExpenseRecords.FindAsync(id);
            if (item is null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExpenseRecordModel model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var maxId = await _db.ExpenseRecords.MaxAsync(e => (int?)e.Id) ?? 0;
            model.Id = maxId + 1;
            _db.ExpenseRecords.Add(model);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = model.Id }, model);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseRecordModel model)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            if (id != model.Id) model.Id = id;

            var exists = await _db.ExpenseRecords.AnyAsync(e => e.Id == id);
            if (!exists) return NotFound();

            _db.Entry(model).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.ExpenseRecords.FindAsync(id);
            if (entity is null) return NotFound();

            _db.ExpenseRecords.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}