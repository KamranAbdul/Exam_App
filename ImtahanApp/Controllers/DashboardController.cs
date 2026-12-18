using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ImtahanApp.Data;

namespace ImtahanApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            ViewBag.DersSayi = _context.Dersler.Count();
            ViewBag.SagirdSayi = _context.Sagirdler.Count();
            ViewBag.ImtahanSayi = _context.Imtahanlar.Count();

            return View();
        }
    }
}