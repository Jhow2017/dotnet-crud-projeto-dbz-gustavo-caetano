using ProjetoDBZ.Data;
using ProjetoDBZ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ProjetoDBZ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CharactersController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public CharactersController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCharacter([FromBody] Character character)
        {
            // if (!ModelState.IsValid) return BadRequest(ModelState); não precisa pois o model state é valido por padrão

            _appDbContext.Characters.Add(character);
            await _appDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCharacter), new { id = character.Id }, character);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Character>>> GetCharacters()
        {
            var characters = await _appDbContext.Characters.ToListAsync();
            return Ok(characters);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Character>> GetCharacter(Guid id)
        {
            var character = await _appDbContext.Characters.FindAsync(id);
            return character != null ? Ok(character) : NotFound("Character not found");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCharacter(Guid id, [FromBody] Character character)
        {
            var characterToUpdate = await _appDbContext.Characters.FindAsync(id);
            if (characterToUpdate == null)
            {
                return NotFound("Character not found");
            }

            character.Id = id;
            _appDbContext.Entry(characterToUpdate).CurrentValues.SetValues(character);
            await _appDbContext.SaveChangesAsync();
            return StatusCode(200, characterToUpdate);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCharacter(Guid id)
        {
            var character = await _appDbContext.Characters.FindAsync(id);
            if (character == null)
            {
                return NotFound("Character not found");
            }
            _appDbContext.Characters.Remove(character);
            await _appDbContext.SaveChangesAsync();
            return Ok("Character deleted successfully");
        }
    }
}
