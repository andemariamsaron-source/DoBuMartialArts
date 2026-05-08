using Microsoft.AspNetCore.Mvc;
namespace DoBuMartialArts.Controllers
{
    public class ClassesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
