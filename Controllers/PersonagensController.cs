using Microsoft.AspNetCore.Mvc;
using ProjetoDBZ.Data;

namespace ProjetoDBZ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonsagensController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public PersonsagensController(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }
    }
}