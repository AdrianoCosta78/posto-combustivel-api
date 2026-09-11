using PostoCombustivel.API.Models;
using PostoCombustivel.API.Interfaces;

namespace PostoCombustivel.API.Repositories
{
    public class AbastecimentoRepository : IAbastecimentoRepository
    {
        private readonly List<Abastecimento> _abastecimentos = new();
        public void Adicionar(Abastecimento abastecimento)
        {
            _abastecimentos.Add(abastecimento);
        }

        public IEnumerable<Abastecimento> ObterTodos()
        {
            return _abastecimentos;
        }
    }
}
