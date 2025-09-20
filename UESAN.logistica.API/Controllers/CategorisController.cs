using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UESAN.logistica.API.Data;

namespace UESAN.logistica.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorisController : ControllerBase
    {
        private readonly LogisticaDbContext _context;

        public CategorisController(LogisticaDbContext context)
        {
            _context = context;
        }

        // GET: api/Categoris
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Categori>>> GetCategori()
        {
            return await _context.Categori.ToListAsync();
        }

        // GET: api/Categoris/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Categori>> GetCategori(int id)
        {
            var categori = await _context.Categori.FindAsync(id);

            if (categori == null)
            {
                return NotFound();
            }

            return categori;
        }

        // PUT: api/Categoris/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategori(int id, Categori categori)
        {
            if (id != categori.IdCagoria)
            {
                return BadRequest();
            }

            _context.Entry(categori).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoriExists(id))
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

        // POST: api/Categoris
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Categori>> PostCategori(Categori categori)
        {
            _context.Categori.Add(categori);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCategori", new { id = categori.IdCagoria }, categori);
        }

        // DELETE: api/Categoris/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategori(int id)
        {
            var categori = await _context.Categori.FindAsync(id);
            if (categori == null)
            {
                return NotFound();
            }

            _context.Categori.Remove(categori);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CategoriExists(int id)
        {
            return _context.Categori.Any(e => e.IdCagoria == id);
        }
    }
}
