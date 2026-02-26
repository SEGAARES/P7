using System.Collections.Generic;
using P7.Domain;

namespace P7.Application
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IProductProxy _proxy;

        public ProductService(IProductRepository repository, IProductProxy proxy)
        {
            _repository = repository;
            _proxy = proxy;
        }

        public void AddProduct(Product product)
        {
            _repository.Add(product);
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _repository.GetAll();
        }

        public void DeleteProduct(int id)
        {
            _repository.Delete(id);
        }

        public IEnumerable<Product> SearchByName(string name)
        {
            return _repository.SearchByName(name);
        }
    }
}
