using Practise.Data;
using Practise.Models;
using Practise.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practise.Services
{
    public class ProductService : IProductService
    {
        AppDbContext appdbcontext = new AppDbContext();
        public void Create()
        {
            appdbcontext.products.Add(new Product());
        }
        public Product Delete()
        {
            appdbcontext.products.Remove(new Product());
        }
        public List<Product> GetAll()
        {
            return appdbcontext.products[appdbcontext.products.Count];
        }
        public Product GetById(int id)
        {

            return appdbcontext.products.FirstOrDefault(p => p.Id == id);

        }
        public Product SortByPrice()
        {
              appdbcontext.products.OrderBy(p => p.Price).ToList();
           
            
        }

    }

}
