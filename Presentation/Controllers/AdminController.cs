using Microsoft.AspNetCore.Mvc;

namespace InvoiceManagement.Presentation.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
