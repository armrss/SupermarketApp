using System.Collections.Generic;
using Supermarket.Shared.Models;

namespace Supermarket.Server.Repositories
{
    public interface IProductRepository
    {
        IEnumerable<Product> GetAll();
        Product GetById(int id);
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
        IEnumerable<Product> Search(string name = null, string category = null, decimal? minPrice = null, decimal? maxPrice = null);
    }
}