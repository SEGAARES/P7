using System.Collections.Generic;
using P7.Domain;

namespace P7.Application
{
    public interface IProductService
    {
        void AddProduct(Product product);

        IEnumerable<Product> GetAllProducts();

        void DeleteProduct(int id);

        IEnumerable<Product> SearchByName(string name);
    }
}
