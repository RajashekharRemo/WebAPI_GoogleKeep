using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPI_GoogleKeep.Interfaces.Notes;

namespace WebAPI_GoogleKeep.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly INotes notes;
        public NotesController(INotes _notes)
        {
            this.notes = _notes;
        }

        [HttpGet("getNotesByUserID")]
        public async Task<IActionResult> getNotesByUserID(long userId)
        {
            var response = await notes.getNotesByUserID(userId);
            return Ok(response);
        }

    }
}
