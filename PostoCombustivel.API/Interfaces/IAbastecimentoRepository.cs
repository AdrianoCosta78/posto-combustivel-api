using PostoCombustivel.API.Models;

namespace PostoCombustivel.API.Interfaces
{
    public interface IAbastecimentoRepository
    {
        void Adicionar(Abastecimento abastecimento);

        IEnumerable<Abastecimento> ObterTodos();
    }
}
