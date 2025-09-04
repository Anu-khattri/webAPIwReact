using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplicationfirst.Data;
using WebApplicationfirst.Models;

namespace WebApplicationfirst.Controllers

{
    public class ProductController: ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("api/products")]
        public async  Task<IActionResult> GetProducts(){
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        [HttpGet("api/products{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product== null)
            {
                return NotFound();
            }
            return Ok(product);
        }


        [HttpPost("api/products")]

        public async Task<IActionResult> CreateProduct([FromBody] Models.Product product)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut("api/products/{id}")]

        public async Task<IActionResult> UpdateProduct(int id, Product product)
        {
            if (id!= product.Id)
            {
                return BadRequest();
            }

            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null)
                return NotFound();

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Category = product.Category;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("api/products/{id}")]

        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
             return NotFound();


            _context.Products.Remove(product);
             await _context.SaveChangesAsync();

            return NoContent();

        }


    }

}
