namespace CatalogAPI.Repositories;
using CatalogAPI.Entites;
using CatalogAPI.Helpers;
 
public interface IProductRepository
{
    Task<List<Product>> GetAll();
    Task <Product> GetById(int id);
    Task<bool> Create(Product theProduct);
    Task<bool> Update(Product producttoUpdate);
    Task<bool> Delete(int id); 
}