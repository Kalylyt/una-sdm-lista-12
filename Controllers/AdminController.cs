using Microsoft.AspNetCore.Mvc;
using NikeStoreApi.Data;

namespace NikeStoreApi.Controllers
{
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("balanco")]
        public IActionResult GetBalanco()
        {
            var pedidos = _context.Pedidos.ToList();

            decimal faturamentoTotal = pedidos.Sum(p =>
            {
                var produto = _context.Produtos.Find(p.ProdutoId);
                return produto != null ? produto.Preco * p.QuantidadeItens : 0;
            });

            int produtosEstoqueZerado = _context.Produtos
                .Count(p => p.QuantidadeEstoque == 0);

            return Ok(new
            {
                FaturamentoTotal = faturamentoTotal,
                ProdutosEstoqueZerado = produtosEstoqueZerado
            });
        }
    }
}