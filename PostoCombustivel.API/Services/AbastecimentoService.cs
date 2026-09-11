using Microsoft.VisualBasic;
using PostoCombustivel.API.DTOs;
using PostoCombustivel.API.Interfaces;
using PostoCombustivel.API.Models;

namespace PostoCombustivel.API.Services
{
    public class AbastecimentoService : IAbastecimentosService
    {
        private readonly IAbastecimentoRepository _abastecimentoRepository;
        private readonly ICombustivelRepository _combustivelRepository;

        public AbastecimentoService(IAbastecimentoRepository abastecimentoRepository, ICombustivelRepository combustivelRepository)
        {
            _abastecimentoRepository = abastecimentoRepository;
            _combustivelRepository = combustivelRepository;
        }

        public Abastecimento RealizarAbastecimento(CriarAbastecimentoDto dto)
        {
            if (dto.QuantidadeLitros < 2)
            {
                throw new ArgumentException("A quantidade mínima para abastecimento é 2 litros.");
            }

            var combustivel = _combustivelRepository.ObterPorId(dto.CombustivelId);

            if (combustivel == null)
            {
                throw new ArgumentException("Combustível não encontrado.");
            }

            var abastecimento = new Abastecimento
            {
                BombaId = dto.BombaId,
                CombustivelId = dto.CombustivelId,
                QuantidadeLitros = dto.QuantidadeLitros,
                ValorLitro = combustivel.ValorLitro,
                ValorTotal = dto.QuantidadeLitros * combustivel.ValorLitro,
                DataHora = DateTime.Now
            };

            _abastecimentoRepository.Adicionar(abastecimento);

            return abastecimento;
        }

        public IEnumerable<Abastecimento> ObterTodos()
        {
            return _abastecimentoRepository.ObterTodos();
        }
    }
}
