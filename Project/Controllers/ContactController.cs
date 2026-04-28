using Microsoft.AspNetCore.Mvc;

namespace CyberHash.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
