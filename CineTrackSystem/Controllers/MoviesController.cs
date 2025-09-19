
using CineTrackSystem.Data;

using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using RentalManagement.Models;

using System.Collections.Generic;

using System.Linq;

using System.Threading.Tasks;

namespace RentalManagement.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class MoviesController : ControllerBase

    {

        private readonly AppDbContext _context;

        public MoviesController(AppDbContext context)

        {

            _context = context;

        }

        // GET: api/Movies

        [HttpGet]

        public async Task<ActionResult<IEnumerable<Movie>>> GetMovies()

        {

            return await _context.Movies.ToListAsync();

        }

        // GET: api/Movies/5

        [HttpGet("{id}")]

        public async Task<ActionResult<Movie>> GetMovie(int id)

        {

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)

                return NotFound();

            return movie;

        }

        // POST: api/Movies

        [HttpPost]

        public async Task<ActionResult<Movie>> AddMovie([FromBody] Movie movie)

        {

            if (movie == null)

                return BadRequest("Movie data is required");

            movie.MovieID = 0; // ensure new entry

            movie.CreatedAt = System.DateTime.Now;

            movie.UpdatedAt = System.DateTime.Now;

            _context.Movies.Add(movie);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMovie), new { id = movie.MovieID }, movie);

        }

        // PUT: api/Movies/5

        [HttpPut("{id}")]

        public async Task<IActionResult> UpdateMovie(int id, [FromBody] Movie movie)

        {

            if (id != movie.MovieID)

                return BadRequest("Movie ID mismatch");

            movie.UpdatedAt = System.DateTime.Now;

            _context.Entry(movie).State = EntityState.Modified;

            try

            {

                await _context.SaveChangesAsync();

            }

            catch (DbUpdateConcurrencyException)

            {

                if (!_context.Movies.Any(e => e.MovieID == id))

                    return NotFound();

                else

                    throw;

            }

            return NoContent();

        }

        // DELETE: api/Movies/5

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteMovie(int id)

        {

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)

                return NotFound();

            _context.Movies.Remove(movie);

            await _context.SaveChangesAsync();

            return NoContent();

        }

    }

}

