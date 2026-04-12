using Microsoft.AspNetCore.Mvc;
using NikeStoreApi.Data;
using NikeStoreApi.Models;

namespace NikeStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PedidosController(AppDbContext context)
        {
            _context = context;
        }

        // GET detalhado com nome do cliente e produto
        [HttpGet]
        public IActionResult GetAll()
        {
            var pedidos = _context.Pedidos.ToList();

            var resultado = pedidos.Select(p =>
            {
                var produto = _context.Produtos.Find(p.ProdutoId);
                var cliente = _context.Clientes.Find(p.ClienteId);

                return new
                {
                    p.Id,
                    p.DataPedido,
                    p.QuantidadeItens,
                    NomeCliente = cliente?.NomeCompleto ?? "Desconhecido",
                    NomeProduto = produto?.Nome ?? "Desconhecido"
                };
            });

            return Ok(resultado);
        }

        [HttpPost]
        public IActionResult Create(Pedido pedido)
        {
            var produto = _context.Produtos.Find(pedido.ProdutoId);

            if (produto == null)
                return NotFound("Produto não encontrado.");

            if (produto.QuantidadeEstoque < pedido.QuantidadeItens)
                return Conflict("Estoque insuficiente para este modelo.");

            produto.QuantidadeEstoque -= pedido.QuantidadeItens;

            if (produto.Nome.Contains("Air Jordan"))
                Console.WriteLine("Alerta de Hype: Um Air Jordan acaba de ser vendido!");

            pedido.DataPedido = DateTime.Now;
            _context.Pedidos.Add(pedido);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetAll), new { id = pedido.Id }, pedido);
        }
    }
}