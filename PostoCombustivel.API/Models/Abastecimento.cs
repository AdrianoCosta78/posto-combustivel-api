namespace PostoCombustivel.API.Models
{
    public class Abastecimento
    {
        public int Id { get; set; }
        public int BombaId { get; set; }
        public int CombustivelId { get; set; }
        public decimal QuantidadeLitros { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorLitro { get; set; }
        public DateTime DataHora { get; set; }
    }
}
