namespace APIDelivery.DTOs
{
    public class PedidoDTO
    {
        public List<ProdutoDTO> Produtos { get; set; }
        public decimal ValorTotal { get; set; }
        public string Cliente { get; set; }
        public int TempoEmMinutos { get; set; }
        public string Status { get; set; }
    }
}
