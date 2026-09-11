using PostoCombustivel.API.Interfaces;
using PostoCombustivel.API.Models;

namespace PostoCombustivel.API.Repositories
{
    public class CombustivelRepository : ICombustivelRepository
    {
        public IEnumerable<Combustivel> ObterTodos()
        {
            return new List<Combustivel>
            {
                new Combustivel
                {
                    Id = 1,
                    Nome = "Gasolina",
                    ValorLitro = 6.49m
                },
                new Combustivel
                {
                    Id = 2,
                    Nome = "Etanol",
                    ValorLitro = 4.29m
                },
                new Combustivel
                {
                    Id = 3,
                    Nome = "Diesel",
                    ValorLitro = 6.09m
                }
            };
        }

        public Combustivel? ObterPorId(int id)
        {
            return ObterTodos().FirstOrDefault(c => c.Id == id);
        }  
    }
}
