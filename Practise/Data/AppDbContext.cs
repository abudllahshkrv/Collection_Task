
using Practise.Models;

namespace Practise.Data
{
    public class AppDbContext
    {
        public  List<Product> products { get; set; } = new();
    }
}
