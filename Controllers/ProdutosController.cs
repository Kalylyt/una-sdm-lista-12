using Microsoft.AspNetCore.Mvc;
using NikeStoreApi.Data;
using NikeStoreApi.Models;

namespace NikeStoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProdutosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.Produtos.ToList());

        [HttpPost]
        public IActionResult Create(Produto produto)
        {
            if (produto.Preco <= 0)
                return BadRequest("O preço deve ser maior que zero.");

            _context.Produtos.Add(produto);
            _context.SaveChanges();
            return CreatedAtAction(nameof(GetAll), new { id = produto.Id }, produto);
        }
    }
}