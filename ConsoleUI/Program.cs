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
            ProductManager productManager = new ProductManager(new EfProductDal());//new InMemoryProductDal()

            foreach (var p in productManager.GetByUnitPrice(50,100)) //productManager.GetAll()    productManager.GetAllByCategoryId(2)  ...vb
            {
                Console.WriteLine(p.ProductName);
            }
            productManager.GetAll();
        }
    }
}
