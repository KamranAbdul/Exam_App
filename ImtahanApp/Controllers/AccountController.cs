using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace ImtahanApp.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == "admin" && password == "12345")
            {
                HttpContext.Session.SetString("Username", username);

                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Login və ya password yanlışdır!";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }
    }
}