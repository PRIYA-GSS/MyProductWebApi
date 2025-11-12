using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyProductApi.Data;
using MyProductApi.Models;

namespace MyProductApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        //Get api/products
        [HttpGet]
        public IActionResult GetAll() => Ok(_context.Products.ToList());
        //GET: api/products/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var product = _context.Products.Find(id);
            return product == null ? NotFound() : Ok(product);
        }
        //POST: api/products

        [HttpPost]
        public IActionResult Create(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }
        //PUT: api/product/5

        [HttpPut("{id}")]
        public IActionResult Update(int id, Product updated)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();

            product.Name = updated.Name;
            product.Price = updated.Price;
            product.Stock = updated.Stock;

            _context.SaveChanges();
            return NoContent();


        }
        //DELETE: api/product/5

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if(product == null) return NotFound();

            _context.Products.Remove(product);
            _context.SaveChanges();
            return NoContent();
        }

    }
}
