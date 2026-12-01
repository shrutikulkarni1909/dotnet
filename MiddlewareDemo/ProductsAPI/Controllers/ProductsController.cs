using Microsoft.AspNetCore.Mvc;
using ProductsAPI.Models;

namespace ProductsAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProductsController : ControllerBase
{
    private static List<Product> products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 50000 },
        new Product { Id = 2, Name = "Mouse", Price = 500 }       
    };

    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(products);
    }

    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        var product = products.FirstOrDefault(p=> p.Id == id);

        if(product == null)
            return NotFound("Product not found");
        
        return Ok(product);
    }

    [HttpPost]
    public IActionResult AddProduct(Product product)
    {
        product.Id = products.Count == 0
            ? 1
            : products.Max(p => p.Id) + 1;

        products.Add(product);

        return CreatedAtAction(
            nameof(GetProduct),
            new { id = product.Id },
            product
        );
    }

     [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, Product updatedProduct)
    {
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound("Product not found");

        product.Name = updatedProduct.Name;
        product.Price = updatedProduct.Price;

        return Ok(product);
    }

     [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        var product = products.FirstOrDefault(p => p.Id == id);

        if (product == null)
            return NotFound("Product not found");

        products.Remove(product);

        return Ok("Product deleted successfully");
    }
    [HttpGet("error")]
    public IActionResult TestError()
    {
        throw new Exception("Testing exception middleware");
    }

}