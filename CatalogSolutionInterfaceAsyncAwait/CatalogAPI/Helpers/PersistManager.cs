namespace CatalogAPI.Helpers;
using CatalogAPI.Entites;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;


public class PersistManager
 
{
    public static async Task<List<Product>> Load(string filePath)
    {
        List<Product> products = new List<Product>();
        if (File.Exists(filePath))
        {
            string json = await File.ReadAllTextAsync(filePath);
            products =  JsonSerializer.Deserialize<List<Product>>(json);
        }
        return products;
    }

    public static async Task <bool> Dump(string filePath, List<Product> products)
    {

        Boolean status = false;
        try
        {
            string json = JsonSerializer.Serialize(products, JsonSerializerOptions.Default);
            await File.WriteAllTextAsync(filePath, json);
            status = true;
        }
        catch (Exception exp)
        {

        }
        finally
        {

        }
        return status;
    }
}
    
