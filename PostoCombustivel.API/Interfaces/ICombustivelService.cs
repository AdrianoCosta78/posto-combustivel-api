using PostoCombustivel.API.Models;

namespace PostoCombustivel.API.Interfaces
{
    public interface ICombustivelService
    {
        IEnumerable<Combustivel> ObterTodos();
    }
}
