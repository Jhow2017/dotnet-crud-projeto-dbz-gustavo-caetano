using ProjetoDBZ.Data;
using ProjetoDBZ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ProjetoDBZ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonagensController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public PersonagensController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddPersonagem(Personagem personagem)
        {
            _appDbContext.DBZ.Add(personagem);
            await _appDbContext.SaveChangesAsync();
            return CreatedAtAction(nameof(AddPersonagem), new { id = personagem.Id }, personagem);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Personagem>>> GetPersonagens()
        {
            var personagens = await _appDbContext.DBZ.ToListAsync();
            return Ok(personagens);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Personagem>> GetPersonagem(Guid id)
        {
            var personagem = await _appDbContext.DBZ.FindAsync(id);
            return personagem != null ? Ok(personagem) : NotFound("Personagem não encontrado");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePersonagem(Guid id, [FromBody] Personagem personagem)
        {
            var personagemToUpdate = await _appDbContext.DBZ.FindAsync(id);
            if (personagemToUpdate == null)
            {
                return NotFound("Personagem não encontrado");
            }

            personagem.Id = id;
            _appDbContext.Entry(personagemToUpdate).CurrentValues.SetValues(personagem);
            await _appDbContext.SaveChangesAsync();
            return StatusCode(200, personagemToUpdate);
        }
    }
}
