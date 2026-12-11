using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Data.Seed
{
    public static class InitialData
    {
        public static IEnumerable<Product> Products => new List<Product>
        {
            Product.Create(new Guid("00000000-0000-0000-0000-000000000001"), "10000$", new List<string> { "Category1", "Category2" }, "Samsung Galaxy S26", "ImageFile1.jpg", 10.99M)
        };
    }
}