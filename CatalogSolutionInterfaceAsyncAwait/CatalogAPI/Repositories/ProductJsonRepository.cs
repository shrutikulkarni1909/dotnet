namespace CatalogAPI.Repositories;
using CatalogAPI.Entites;
using CatalogAPI.Helpers;
using System.Threading.Tasks;

 
public class ProductJsonRepository:IProductRepository
{

    string filePath = @"E:\Projects\dotnet\CatalogSolutionInterfaceAsyncAwait\CatalogAPI\Data\products.json";
    public ProductJsonRepository() { }

    public async Task<List<Product>> GetAll()
    {
        Console.WriteLine("get all method invoked");
        List<Product> allProducts = await PersistManager.Load(filePath);
        return  allProducts;
    }

    public async Task<Product> GetById(int id)
    {
        List<Product> allProducts = await GetAll();
        Product theProduct = null;

        for (int i = 0; i < allProducts.Count; i++)
        {
            if (allProducts[i].Id == id)
            {
                theProduct = allProducts[i];
                return theProduct;
            }
        }
        return theProduct;
    }


    public async Task<bool> Create(Product theProduct)
    {
        bool status = false;
        List<Product> allProducts = await GetAll();
        allProducts.Add(theProduct);
        await PersistManager.Dump(filePath, allProducts);
        status = true;
        return status;
    }

    public async Task<bool> Update(Product producttoUpdate)
    {
        bool status = false;
        Product existingProduct = await GetById(producttoUpdate.Id);
        if (existingProduct != null)
        {
            existingProduct = producttoUpdate;
            List<Product> allProducts =await GetAll();
            await PersistManager.Dump(filePath, allProducts);
            status = true;
        }

        return status;
    }

    public async Task<bool> Delete(int id)
    {
        bool status = false;
        Product existingProduct = await GetById(id);
        if (existingProduct != null)
        {
            List<Product> allProducts = await GetAll();
            allProducts.Remove(existingProduct);
            await PersistManager.Dump(filePath, allProducts);
            status = true;
        }
        return status;
    }
}