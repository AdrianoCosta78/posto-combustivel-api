using PostoCombustivel.API.DTOs;
using PostoCombustivel.API.Models;

namespace PostoCombustivel.API.Interfaces
{
    public interface IAbastecimentosService
    {
        Abastecimento RealizarAbastecimento(CriarAbastecimentoDto dto);

        IEnumerable<Abastecimento> ObterTodos(); 
    }
}
