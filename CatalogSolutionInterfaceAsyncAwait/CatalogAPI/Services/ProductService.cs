namespace CatalogAPI.Services;
using CatalogAPI.Entites;
using CatalogAPI.Repositories;
using System.Threading.Tasks;

public class ProductService : IProductService
{

private IProductRepository _repository;

    public ProductService(IProductRepository repo)
    {
        this._repository=repo;
        
    }

    public async Task<List<Product>> GetAllProducts()
    {
        List<Product> products=new List<Product>();
        products=await _repository.GetAll();
        return  products;
    }

    public async Task<Product> GetProductById(int id)
    {
        Product product;
        product =await this._repository.GetById(id);
        return product;
       
    }

    public async Task<bool> Intsert(Product product)
    {
        bool status=await this._repository.Create(product);
        return false;
    }

    public async Task<bool> Update(Product product)
    {
        bool status=await this._repository.Update(product);
        return status;
    }
    public async Task<bool> Delete(int id)
    {

        return await this._repository.Delete(id);
    }
}