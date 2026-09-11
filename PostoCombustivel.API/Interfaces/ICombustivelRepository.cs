using PostoCombustivel.API.Models;

namespace PostoCombustivel.API.Interfaces
{
    public interface ICombustivelRepository
    {
        IEnumerable<Combustivel> ObterTodos();  

        Combustivel? ObterPorId(int id);
    }
}
