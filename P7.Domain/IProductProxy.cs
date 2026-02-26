using System.Collections.Generic;

namespace P7.Domain
{
    public interface IProductProxy
    {
        IEnumerable<Product> GetExternalProducts();
    }
}
