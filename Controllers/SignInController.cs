using Microsoft.AspNetCore.Mvc;

namespace todo_app.Controllers
{
    public class SignInController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
