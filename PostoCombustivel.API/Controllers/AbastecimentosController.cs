using Microsoft.AspNetCore.Mvc;
using PostoCombustivel.API.DTOs;


namespace PostoCombustivel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AbastecimentosController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] CriarAbastecimentoDto dto)
        {
            return Ok(dto);
        }
    }
}
