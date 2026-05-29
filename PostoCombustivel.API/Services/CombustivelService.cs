using PostoCombustivel.API.Models;
using PostoCombustivel.API.Interfaces;

namespace PostoCombustivel.API.Services
{
    public class CombustivelService : ICombustivelService
    {
        private readonly ICombustivelRepository _combustivelRepository;

        public CombustivelService(ICombustivelRepository combustivelRepository)
        {
            _combustivelRepository = combustivelRepository;
        }
        public IEnumerable<Combustivel> ObterTodos()
        {
           return _combustivelRepository.ObterTodos();
        }

    }
}
