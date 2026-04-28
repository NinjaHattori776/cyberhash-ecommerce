using Microsoft.AspNetCore.Mvc;
using CyberHash.Models.Interface;

namespace CyberHash.Controllers
{
    public class ProductsController : Controller
    {
        private IProductRepository productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        } 

        public IActionResult Shop()
        {
            return View(productRepository.GetAllProducts());
        }

        public IActionResult Detail(int id)
        {
           var Product=  productRepository.GetProductDetail(id);
            if (Product == null)
            {
                return NotFound();
            }
            return View(Product);
            }
    }
}
