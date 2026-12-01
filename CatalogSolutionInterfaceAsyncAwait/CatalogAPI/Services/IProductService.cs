namespace CatalogAPI.Services;
using CatalogAPI.Entites;
public interface IProductService
{
    
    Task<List<Product>> GetAllProducts();
    Task<Product> GetProductById(int id);
    Task<bool> Intsert(Product product);
    Task<bool> Update(Product product);
    Task<bool> Delete(int id);
}