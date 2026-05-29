namespace PostoCombustivel.API.Models
{
    public class Abastecimento
    {
        public int Id { get; set; }
        public int BonbaId { get; set; }
        public int CombustivelId { get; set; }
        public decimal QuantidadeLitros { get; set; }
        public decimal ValorTotal { get; set; }
        public DateTime DataHora { get; set; }
    }
}
