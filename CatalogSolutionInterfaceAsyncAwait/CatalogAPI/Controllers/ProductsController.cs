using Microsoft.AspNetCore.Mvc;
using CatalogAPI.Entites;
using CatalogAPI.Repositories;
using CatalogAPI.Services;
using System.Threading.Tasks;
namespace CatalogAPI.Controllers;



[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private IProductService _service;
    //construcor DI
    public ProductsController(IProductService svc)
    {
        this._service=svc;
    }

    [HttpGet]
    public async Task<List<Product>> GetAll()
    {
        List<Product> products = await this._service.GetAllProducts();
        return products;

    }

    // GET: api/products/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetById(int id)
    {

        Product product = await _service.GetProductById(id);
        if (product == null)
        {
            return NotFound("Product not found");
        }
        return  Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>>Add(Product product)
    {   
      await this._service.Intsert(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product
        );
    }

    // PUT: api/products/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product product)
    {
        if (id != product.Id)
        {
            return BadRequest("Product ID mismatch");
        }

        bool result = await _service.Update(product);
        if (!result)
        {
            return NotFound("Product not found");
        }

        return Ok("Product updated successfully");
    }

    // DELETE: api/products/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    { 
        bool result = await _service.Delete(id);
        if (!result)
        {
            return NotFound("Product not found");
        }
        return Ok("Product deleted successfully");
    }
}