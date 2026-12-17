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
            Product.Create(new Guid("00000000-0000-0000-0000-000000000001"), "10000$", new List<string> { "Category1", "Category2" }, "Samsung Galaxy S26", "ImageFile1.jpg", 10.99M),          
            Product.Create(new Guid("00000000-0000-0000-0000-000000000002"), "20000$", new List<string> { "Category3", "Category4" }, "Apple iPhone 15", "ImageFile2.jpg", 20.99M),
            Product.Create(new Guid("00000000-0000-0000-0000-000000000003"), "30000$", new List<string> { "Category5", "Category6" }, "Google Pixel 9", "ImageFile3.jpg", 30.99M),
            Product.Create(new Guid("00000000-0000-0000-0000-000000000004"), "40000$", new List<string> { "Category7", "Category8" }, "OnePlus 12", "ImageFile4.jpg", 40.99M),
            Product.Create(new Guid("00000000-0000-0000-0000-000000000005"), "50000$", new List<string> { "Category9", "Category10" }, "Sony Xperia 1 V", "ImageFile5.jpg", 50.99M),
            Product.Create(new Guid("00000000-0000-0000-0000-000000000006"), "60000$", new List<string> { "Category11", "Category12" }, "Xiaomi Mi 13", "ImageFile6.jpg", 60.99M),
        };
    }
}