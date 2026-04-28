using Microsoft.AspNetCore.Mvc;
using CyberHash.Models.Interface;


namespace CyberHash.Controllers
{
    public class HomeController : Controller
    {
        private IProductRepository productRepository;
        public HomeController(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }
        public IActionResult Index()
        {
            return View(productRepository.GetTrendingProducts());
        }
    }
}
