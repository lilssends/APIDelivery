using APIDelivery.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace APIDelivery.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        public const string Pedidos = @"[{""Produtos"":[{""Nome"":""Pizza Margherita"",""ValorUn"":45,""Quantidade"":1,""ValorTotal"":45},{""Nome"":""Refrigerante 2L"",""ValorUn"":10,""Quantidade"":1,""ValorTotal"":10}],""ValorTotal"":55,""Cliente"":""Ana Souza"",""TempoEmMinutos"":35,""Status"":""Pendente""},{""Produtos"":[{""Nome"":""X-Burger"",""ValorUn"":25,""Quantidade"":2,""ValorTotal"":50},{""Nome"":""Batata Frita"",""ValorUn"":15,""Quantidade"":1,""ValorTotal"":15}],""ValorTotal"":65,""Cliente"":""Bruno Lima"",""TempoEmMinutos"":20,""Status"":""Em preparo""},{""Produtos"":[{""Nome"":""Sushi Combo 12 peças"",""ValorUn"":40,""Quantidade"":1,""ValorTotal"":40},{""Nome"":""Água com gás"",""ValorUn"":6,""Quantidade"":2,""ValorTotal"":12}],""ValorTotal"":52,""Cliente"":""Carla Mendes"",""TempoEmMinutos"":45,""Status"":""Finalizado""},{""Produtos"":[{""Nome"":""Feijoada Completa"",""ValorUn"":35,""Quantidade"":2,""ValorTotal"":70},{""Nome"":""Coca-Cola Lata"",""ValorUn"":7,""Quantidade"":2,""ValorTotal"":14}],""ValorTotal"":84,""Cliente"":""Diego Ferreira"",""TempoEmMinutos"":50,""Status"":""Cancelado""},{""Produtos"":[{""Nome"":""Hamburguer Vegano"",""ValorUn"":30,""Quantidade"":1,""ValorTotal"":30},{""Nome"":""Suco Natural"",""ValorUn"":12,""Quantidade"":1,""ValorTotal"":12}],""ValorTotal"":42,""Cliente"":""Eduarda Castro"",""TempoEmMinutos"":25,""Status"":""Em entrega""},{""Produtos"":[{""Nome"":""Pizza Calabresa"",""ValorUn"":48,""Quantidade"":1,""ValorTotal"":48},{""Nome"":""Guaraná 1L"",""ValorUn"":9,""Quantidade"":1,""ValorTotal"":9}],""ValorTotal"":57,""Cliente"":""Felipe Martins"",""TempoEmMinutos"":40,""Status"":""Pendente""},{""Produtos"":[{""Nome"":""Yakissoba"",""ValorUn"":32,""Quantidade"":1,""ValorTotal"":32},{""Nome"":""Rolinho Primavera"",""ValorUn"":6,""Quantidade"":4,""ValorTotal"":24}],""ValorTotal"":56,""Cliente"":""Gabriela Rocha"",""TempoEmMinutos"":30,""Status"":""Em preparo""},{""Produtos"":[{""Nome"":""Pastel Carne"",""ValorUn"":8,""Quantidade"":3,""ValorTotal"":24},{""Nome"":""Caldo de Cana"",""ValorUn"":6,""Quantidade"":2,""ValorTotal"":12}],""ValorTotal"":36,""Cliente"":""Henrique Gomes"",""TempoEmMinutos"":15,""Status"":""Finalizado""},{""Produtos"":[{""Nome"":""Churrasco Misto"",""ValorUn"":55,""Quantidade"":1,""ValorTotal"":55},{""Nome"":""Cerveja Long Neck"",""ValorUn"":12,""Quantidade"":2,""ValorTotal"":24}],""ValorTotal"":79,""Cliente"":""Isabela Santos"",""TempoEmMinutos"":60,""Status"":""Cancelado""},{""Produtos"":[{""Nome"":""Hot Dog Especial"",""ValorUn"":18,""Quantidade"":2,""ValorTotal"":36},{""Nome"":""Refrigerante Lata"",""ValorUn"":7,""Quantidade"":2,""ValorTotal"":14}],""ValorTotal"":50,""Cliente"":""João Pedro"",""TempoEmMinutos"":20,""Status"":""Em entrega""},{""Produtos"":[{""Nome"":""Pizza Portuguesa"",""ValorUn"":50,""Quantidade"":1,""ValorTotal"":50},{""Nome"":""Refrigerante 2L"",""ValorUn"":10,""Quantidade"":1,""ValorTotal"":10}],""ValorTotal"":60,""Cliente"":""Karen Oliveira"",""TempoEmMinutos"":42,""Status"":""Pendente""},{""Produtos"":[{""Nome"":""Bife à Parmegiana"",""ValorUn"":38,""Quantidade"":1,""ValorTotal"":38},{""Nome"":""Arroz Branco"",""ValorUn"":8,""Quantidade"":2,""ValorTotal"":16}],""ValorTotal"":54,""Cliente"":""Lucas Almeida"",""TempoEmMinutos"":28,""Status"":""Em preparo""},{""Produtos"":[{""Nome"":""Salgados Sortidos"",""ValorUn"":5,""Quantidade"":6,""ValorTotal"":30},{""Nome"":""Suco Laranja"",""ValorUn"":12,""Quantidade"":1,""ValorTotal"":12}],""ValorTotal"":42,""Cliente"":""Mariana Costa"",""TempoEmMinutos"":18,""Status"":""Finalizado""},{""Produtos"":[{""Nome"":""Pizza Quatro Queijos"",""ValorUn"":52,""Quantidade"":1,""ValorTotal"":52},{""Nome"":""Refrigerante 1,5L"",""ValorUn"":8,""Quantidade"":1,""ValorTotal"":8}],""ValorTotal"":60,""Cliente"":""Nicolas Teixeira"",""TempoEmMinutos"":55,""Status"":""Cancelado""},{""Produtos"":[{""Nome"":""Lasanha Bolonhesa"",""ValorUn"":42,""Quantidade"":1,""ValorTotal"":42},{""Nome"":""Coca-Cola Lata"",""ValorUn"":7,""Quantidade"":2,""ValorTotal"":14}],""ValorTotal"":56,""Cliente"":""Olívia Nogueira"",""TempoEmMinutos"":37,""Status"":""Em entrega""},{""Produtos"":[{""Nome"":""Hamburguer Duplo"",""ValorUn"":28,""Quantidade"":1,""ValorTotal"":28},{""Nome"":""Batata Frita"",""ValorUn"":15,""Quantidade"":1,""ValorTotal"":15}],""ValorTotal"":43,""Cliente"":""Paulo Henrique"",""TempoEmMinutos"":22,""Status"":""Pendente""},{""Produtos"":[{""Nome"":""Pizza Frango Catupiry"",""ValorUn"":48,""Quantidade"":1,""ValorTotal"":48},{""Nome"":""Guaraná 2L"",""ValorUn"":9,""Quantidade"":1,""ValorTotal"":9}],""ValorTotal"":57,""Cliente"":""Quésia Moura"",""TempoEmMinutos"":33,""Status"":""Em preparo""},{""Produtos"":[{""Nome"":""Combo Hambúrguer"",""ValorUn"":35,""Quantidade"":2,""ValorTotal"":70},{""Nome"":""Milkshake"",""ValorUn"":18,""Quantidade"":1,""ValorTotal"":18}],""ValorTotal"":88,""Cliente"":""Rafael Barbosa"",""TempoEmMinutos"":40,""Status"":""Finalizado""},{""Produtos"":[{""Nome"":""Esfiha Carne"",""ValorUn"":6,""Quantidade"":5,""ValorTotal"":30},{""Nome"":""Suco Uva"",""ValorUn"":12,""Quantidade"":1,""ValorTotal"":12}],""ValorTotal"":42,""Cliente"":""Sabrina Lopes"",""TempoEmMinutos"":17,""Status"":""Cancelado""},{""Produtos"":[{""Nome"":""Pizza Pepperoni"",""ValorUn"":50,""Quantidade"":1,""ValorTotal"":50},{""Nome"":""Cerveja Lata"",""ValorUn"":8,""Quantidade"":3,""ValorTotal"":24}],""ValorTotal"":74,""Cliente"":""Tiago Cunha"",""TempoEmMinutos"":38,""Status"":""Em entrega""},{""Produtos"":[{""Nome"":""Cachorro Quente"",""ValorUn"":15,""Quantidade"":2,""ValorTotal"":30},{""Nome"":""Refrigerante Lata"",""ValorUn"":7,""Quantidade"":2,""ValorTotal"":14}],""ValorTotal"":44,""Cliente"":""Ursula Ferreira"",""TempoEmMinutos"":19,""Status"":""Pendente""},{""Produtos"":[{""Nome"":""Temaki Salmão"",""ValorUn"":28,""Quantidade"":2,""ValorTotal"":56},{""Nome"":""Água Mineral"",""ValorUn"":5,""Quantidade"":2,""ValorTotal"":10}],""ValorTotal"":66,""Cliente"":""Victor Oliveira"",""TempoEmMinutos"":32,""Status"":""Em preparo""},{""Produtos"":[{""Nome"":""Pizza Chocolate"",""ValorUn"":40,""Quantidade"":1,""ValorTotal"":40},{""Nome"":""Suco Morango"",""ValorUn"":12,""Quantidade"":1,""ValorTotal"":12}],""ValorTotal"":52,""Cliente"":""Wellington Silva"",""TempoEmMinutos"":41,""Status"":""Finalizado""},{""Produtos"":[{""Nome"":""Prato Executivo Frango"",""ValorUn"":28,""Quantidade"":1,""ValorTotal"":28},{""Nome"":""Suco Manga"",""ValorUn"":12,""Quantidade"":1,""ValorTotal"":12}],""ValorTotal"":40,""Cliente"":""Xavier Ramos"",""TempoEmMinutos"":26,""Status"":""Cancelado""},{""Produtos"":[{""Nome"":""Pizza Portuguesa"",""ValorUn"":52,""Quantidade"":1,""ValorTotal"":52},{""Nome"":""Guaraná 2L"",""ValorUn"":9,""Quantidade"":1,""ValorTotal"":9}],""ValorTotal"":61,""Cliente"":""Yasmin Duarte"",""TempoEmMinutos"":37,""Status"":""Em entrega""},{""Produtos"":[{""Nome"":""Tapioca Queijo"",""ValorUn"":12,""Quantidade"":2,""ValorTotal"":24},{""Nome"":""Café Expresso"",""ValorUn"":6,""Quantidade"":2,""ValorTotal"":12}],""ValorTotal"":36,""Cliente"":""Zeca Araújo"",""TempoEmMinutos"":15,""Status"":""Pendente""},{""Produtos"":[{""Nome"":""Pizza Bacon"",""ValorUn"":48,""Quantidade"":1,""ValorTotal"":48},{""Nome"":""Refrigerante Lata"",""ValorUn"":7,""Quantidade"":2,""ValorTotal"":14}],""ValorTotal"":62,""Cliente"":""Alice Rodrigues"",""TempoEmMinutos"":34,""Status"":""Em preparo""},{""Produtos"":[{""Nome"":""Combo Sushi 20 peças"",""ValorUn"":65,""Quantidade"":1,""ValorTotal"":65},{""Nome"":""Chá Verde"",""ValorUn"":8,""Quantidade"":1,""ValorTotal"":8}],""ValorTotal"":73,""Cliente"":""Brenda Carvalho"",""TempoEmMinutos"":55,""Status"":""Finalizado""},{""Produtos"":[{""Nome"":""Pizza Vegetariana"",""ValorUn"":46,""Quantidade"":1,""ValorTotal"":46},{""Nome"":""Água Mineral"",""ValorUn"":5,""Quantidade"":2,""ValorTotal"":10}],""ValorTotal"":56,""Cliente"":""Caio Monteiro"",""TempoEmMinutos"":29,""Status"":""Cancelado""}]";

        [HttpGet]
        public IActionResult GetPedidos()
        {
            var pedidos = JsonConvert.DeserializeObject<List<PedidoDTO>>(Pedidos);
            return Ok(pedidos);
        }

        [HttpGet]
        [Route("StatusdosPedidos")]

        public IActionResult GetStatusPedidos()
        {
            List<PedidoDTO> pedidos = JsonConvert.DeserializeObject<List<PedidoDTO>>(Pedidos);
            List<PedidoDTO> pedidosConcluidos = new List<PedidoDTO>();

            foreach (PedidoDTO pedido in pedidos)
            {
                if (pedido.Status == "Finalizado")
                {
                    pedidosConcluidos.Add(pedido);
                }
            }
            return Ok(pedidosConcluidos);
        }

        [HttpGet]
        [Route("PedidosCaros")]

        public IActionResult GetPedidosCaros()
        {
            List<PedidoDTO> pedidos = JsonConvert.DeserializeObject<List<PedidoDTO>>(Pedidos);
            List<PedidoDTO> pedidosCaros = new List<PedidoDTO>();

            foreach (PedidoDTO pedido in pedidos)
            {
                if (pedido.ValorTotal >= 70)
                {
                    pedidosCaros.Add(pedido);
                }
            }
            return Ok(pedidosCaros);

        }

        [HttpGet]
        [Route("PedidosMaisProdutos")]

        public IActionResult GetPedidosMaisProdutos()
        {
            List<PedidoDTO> pedidos = JsonConvert.DeserializeObject<List<PedidoDTO>>(Pedidos);
            List<PedidoDTO> pedidosComMaisProdutos = new List<PedidoDTO>();
           
            foreach (PedidoDTO pedido in pedidos)
            {
                if (pedido.Produtos.Count >= 2)
                {
                    pedidosComMaisProdutos.Add(pedido);
                }
            }
            return Ok(pedidosComMaisProdutos);
        }

        [HttpGet]
        [Route("PedidosCancelados")]

        public IActionResult GetPedidosCancelados()
        {
            List<PedidoDTO> pedidos = JsonConvert.DeserializeObject<List<PedidoDTO>>(Pedidos);
            List<PedidoDTO> PedidosCancelados = new List<PedidoDTO>();
            decimal valorTotalCancelados = 0;


            foreach (PedidoDTO pedido in pedidos)

            {
                if (pedido.Status == "Cancelado")
                {
                    PedidosCancelados.Add(pedido);
                    valorTotalCancelados += pedido.ValorTotal;

                }

                
            }

            var resultado = new
            {
                PedidosCancelados = PedidosCancelados,
                ValorTotalCancelados = valorTotalCancelados
            };


            return Ok(resultado);
        }


    }
}
