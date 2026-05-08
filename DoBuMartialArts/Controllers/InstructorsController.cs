using Microsoft.AspNetCore.Mvc;

namespace DoBuMartialArts.Controllers
{
    public class InstructorsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}