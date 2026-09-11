using Microsoft.AspNetCore.Mvc;
using PostoCombustivel.API.DTOs;
using PostoCombustivel.API.Interfaces;


namespace PostoCombustivel.API.Controllers
{
    [ApiController]
    [Route("api/abastecimentos")]
    public class AbastecimentosController : ControllerBase
    {
        private readonly IAbastecimentosService _abastecimentosService;

        public AbastecimentosController(IAbastecimentosService abastecimentosService)
        {
            _abastecimentosService = abastecimentosService;
        }

        [HttpPost]
        public IActionResult Post([FromBody] CriarAbastecimentoDto dto)
        {
            var abastecimento = _abastecimentosService.RealizarAbastecimento(dto);

            return Ok(abastecimento);
        }

        [HttpGet]
        public IActionResult Get()
        {
            var abastecimentos = _abastecimentosService.ObterTodos();
            return Ok(abastecimentos);
        }
    }
}
