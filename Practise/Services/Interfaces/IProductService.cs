using Practise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise.Services.Interfaces
{
    internal interface IProductService
    {
        List<Product> GetAll();
        List<Product> GetById(string id);
        void Create(Product product);
        void Edit(int id, Product editedProduct);
        Product Delete(int id);
        List<Product> SortByPrice(int price);
        List<Product> SortByCreatedDate(string date);
        List<Product> SearchByName(string name);
    }
}
