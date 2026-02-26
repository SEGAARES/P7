using Microsoft.Extensions.DependencyInjection;
using P7.Application;
using P7.Domain;
using P7.Infrastructure;

var serviceProvider = new ServiceCollection()
    .AddSingleton<IProductRepository, DatabaseProductRepository>()
    .AddSingleton<IProductProxy, ProductProxy>()
    .AddSingleton<IProductService, ProductService>()
    .BuildServiceProvider();

var productService = serviceProvider.GetService<IProductService>();

productService.AddProduct(new Product
{
    Id = 1,
    Name = "Laptop",
    Price = 25000,
    Photo = "laptop.jpg"
});

productService.AddProduct(new Product
{
    Id = 2,
    Name = "Phone",
    Price = 15000,
    Photo = "phone.jpg"
});

var products = productService.GetAllProducts();

foreach (var product in products)
{
    Console.WriteLine($"{product.Id} - {product.Name} - {product.Price}");
}