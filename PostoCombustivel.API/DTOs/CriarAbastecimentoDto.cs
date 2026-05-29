namespace PostoCombustivel.API.DTOs
{
    public class CriarAbastecimentoDto
    {
        public int BombaId { get; set; }
        public int CombustivelId { get; set; }
        public decimal QuantidadeLitros { get; set; }

    }
}
