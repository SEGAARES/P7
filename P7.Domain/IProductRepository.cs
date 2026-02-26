using System.Collections.Generic;

namespace P7.Domain
{
    public interface IProductRepository
    {
        void Add(Product product);

        void Delete(int id);

        Product GetById(int id);

        IEnumerable<Product> GetAll();

        IEnumerable<Product> SearchByName(string name);
    }
}
