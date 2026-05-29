using Microsoft.AspNetCore.Mvc; 
using PostoCombustivel.API.Models;
using PostoCombustivel.API.Services;
using PostoCombustivel.API.Interfaces;


namespace PostoCombustivel.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CombustiveisController : ControllerBase
    {
        private readonly ICombustivelService _combustivelService;
        public CombustiveisController(ICombustivelService combustivelService)
        {
            _combustivelService = combustivelService;

        }

        [HttpGet]
        public IActionResult Get()
        {
            var combustiveis = _combustivelService.ObterTodos();
            return Ok(combustiveis);
        }
    }
}
