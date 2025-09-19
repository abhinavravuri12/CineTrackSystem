using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;

using CineTrackSystem.Data;

using CineTrackSystem.Models;

namespace CineTrackSystem.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class ActionLogsController : ControllerBase

    {

        private readonly AppDbContext _context;

        public ActionLogsController(AppDbContext context)

        {

            _context = context;

        }

        

        [HttpPost]

        public async Task<IActionResult> PostActionLog([FromBody] ActionLog log)

        {

            if (log == null)

                return BadRequest();

            log.ActionID = 0; 

            _context.ActionLogs.Add(log);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetActionLog), new { id = log.ActionID }, log);

        }

        

        [HttpGet]

        public async Task<ActionResult<IEnumerable<ActionLog>>> GetActionLogs()

        {

            return await _context.ActionLogs.ToListAsync();

        }

        

        [HttpGet("{id}")]

        public async Task<ActionResult<ActionLog>> GetActionLog(int id)

        {

            var log = await _context.ActionLogs.FindAsync(id);

            if (log == null)

                return NotFound();

            return log;

        }

    }

}
