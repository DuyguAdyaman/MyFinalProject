using Business.Concrete;
using DataAccess.Concrete.EntityFramework;
using DataAccess.Concrete.InMemory;
using System;

namespace ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            ProductTest();

            //CategoryTest();

        }

        private static void CategoryTest()
        {
            CategoryManager categoryManager = new CategoryManager(new EfCategoryDal());//new InMemoryProductDal()

            foreach (var category in categoryManager.GetAll()) //productManager.GetAll()    productManager.GetAllByCategoryId(2)  ...vb
            {
                Console.WriteLine(category.CategoryName);
            }
        }

        private static void ProductTest()
        {
            ProductManager productManager = new ProductManager(new EfProductDal());//new InMemoryProductDal()

            //foreach (var p in productManager.GetByUnitPrice(50, 100)) //productManager.GetAll()    productManager.GetAllByCategoryId(2)  ...vb
            //{
            //    Console.WriteLine(p.ProductName);
            //}
            //productManager.GetAll();

            foreach (var product in productManager.GetProductDetails())
            {
                Console.WriteLine(product.ProductName + "/" + product.CategoryName);
            }
        }
    }
}
