using Microsoft.AspNetCore.Mvc;
namespace DoBuMartialArts.Controllers
{
    public class MembershipController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
