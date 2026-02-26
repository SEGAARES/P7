using System.Collections.Generic;
using P7.Domain;

namespace P7.Infrastructure
{
    public class ProductProxy : IProductProxy
    {
        public IEnumerable<Product> GetExternalProducts()
        {
            return new List<Product>
            {
                new Product
                {
                    Id = 100,
                    Name = "External Product",
                    Price = 99.99m,
                    Photo = "external.jpg"
                }
            };
        }
    }
}
