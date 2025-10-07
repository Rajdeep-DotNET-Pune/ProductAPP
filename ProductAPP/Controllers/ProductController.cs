using Microsoft.AspNetCore.Mvc;
using ProductApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace ProductApp.Controllers
{
    public class ProductController : Controller
    {
        // Static list of products
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1000 },
            new Product { Id = 2, Name = "Phone", Price = 500 }
        };

        // Index page with links
        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult DisplayAllProducts()
        {
            return View("DisplayAllProducts", products);
        }

        public IActionResult DisplayProductById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View("DisplayProductById", product);
        }

        public IActionResult AddNewProduct()
        {
            return View(); // Show form
        }

        [HttpPost]
        public IActionResult AddNewProduct(Product product)
        {
            products.Add(product);
            return RedirectToAction("Index");
        }

        public IActionResult UpdateProductPrice(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            return View(product);
        }

        [HttpPost]
        public IActionResult UpdateProductPrice(Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product != null)
            {
                product.Price = updatedProduct.Price;
            }
            return RedirectToAction("Index");
        }

        public IActionResult DeleteProduct(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product != null)
                products.Remove(product);

            return RedirectToAction("Index");
        }
    }
}
