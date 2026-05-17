using Microsoft.AspNetCore.Mvc;

namespace PowerFitness.Controllers
{
    public class AccountController : Controller
    {
       [HttpPost]
        public IActionResult Logout()
        { 
            return RedirectToAction("Index", "Home");
        }
    }
}
