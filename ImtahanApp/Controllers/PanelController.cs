using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ImtahanApp.Data;
using ImtahanApp.Models;

namespace ImtahanApp.Controllers
{
    public class PanelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PanelController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dersler()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var dersler = await _context.Dersler.ToListAsync();

            return View(dersler);
        }
        public async Task<IActionResult> Sagirdler()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var sagirdler = await _context.Sagirdler.ToListAsync();

            return View(sagirdler);
        }
        public async Task<IActionResult> Imtahanlar()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var imtahanlar = await _context.Imtahanlar
                .Include(x => x.Ders)
                .Include(x => x.Sagird)
                .ToListAsync();

            return View(imtahanlar);
        }
        [HttpGet]
        public IActionResult YeniDers()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniDers(Ders ders)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(ders);

            _context.Dersler.Add(ders);

            await _context.SaveChangesAsync();

            return RedirectToAction("Dersler");
        }

        [HttpGet]
        public IActionResult YeniSagird()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniSagird(Sagird sagird)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(sagird);

            _context.Sagirdler.Add(sagird);

            await _context.SaveChangesAsync();

            return RedirectToAction("Sagirdler");
        }

        [HttpGet]
        public async Task<IActionResult> YeniImtahan()
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            ViewBag.Dersler = await _context.Dersler.ToListAsync();
            ViewBag.Sagirdler = await _context.Sagirdler.ToListAsync();

            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> YeniImtahan(Imtahan imtahan)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            // Dərs mövcuddurmu?
            var dersVar = await _context.Dersler
                .AnyAsync(x => x.DersKodu == imtahan.DersKodu);

            // Şagird mövcuddurmu?
            var sagirdVar = await _context.Sagirdler
                .AnyAsync(x => x.Nomresi == imtahan.SagirdNomresi);

            if (!dersVar || !sagirdVar)
            {
                ModelState.AddModelError("", "Dərs və ya şagird tapılmadı.");

                ViewBag.Dersler = await _context.Dersler.ToListAsync();
                ViewBag.Sagirdler = await _context.Sagirdler.ToListAsync();

                return View(imtahan);
            }

            // Eyni gündə təkrar imtahan yoxlaması
            var imtahanVar = await _context.Imtahanlar.AnyAsync(x =>
                x.DersKodu == imtahan.DersKodu &&
                x.SagirdNomresi == imtahan.SagirdNomresi &&
                x.ImtahanTarixi == imtahan.ImtahanTarixi.Date);

            if (imtahanVar)
            {
                ModelState.AddModelError("", "Bu şagird həmin dərsdən bu tarixdə artıq imtahan verib.");

                ViewBag.Dersler = await _context.Dersler.ToListAsync();
                ViewBag.Sagirdler = await _context.Sagirdler.ToListAsync();

                return View(imtahan);
            }

            imtahan.ImtahanTarixi = imtahan.ImtahanTarixi.Date;

            _context.Imtahanlar.Add(imtahan);

            await _context.SaveChangesAsync();

            return RedirectToAction("Imtahanlar");
        }

        [HttpGet]
        public async Task<IActionResult> ImtahanRedakte(
    string dersKodu,
    int sagirdNomresi,
    DateTime imtahanTarixi)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var imtahan = await _context.Imtahanlar.FirstOrDefaultAsync(x =>
                x.DersKodu == dersKodu &&
                x.SagirdNomresi == sagirdNomresi &&
                x.ImtahanTarixi == imtahanTarixi.Date);

            if (imtahan == null)
                return NotFound();

            return View(imtahan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImtahanRedakte(Imtahan model)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var imtahan = await _context.Imtahanlar.FirstOrDefaultAsync(x =>
                x.DersKodu == model.DersKodu &&
                x.SagirdNomresi == model.SagirdNomresi &&
                x.ImtahanTarixi == model.ImtahanTarixi.Date);

            if (imtahan == null)
                return NotFound();

            if (model.Qiymeti < 0 || model.Qiymeti > 255)
            {
                ModelState.AddModelError("", "Qiymət 0 ilə 255 arasında olmalıdır.");
                return View(imtahan);
            }

            imtahan.Qiymeti = model.Qiymeti;

            await _context.SaveChangesAsync();

            return RedirectToAction("Imtahanlar");
        }

        [HttpGet]
        public async Task<IActionResult> EditDers(string id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var ders = await _context.Dersler.FindAsync(id);

            if (ders == null)
                return NotFound();

            return View(ders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDers(string id, Ders ders)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(ders);

            var movcudDers = await _context.Dersler.FindAsync(id);

            if (movcudDers == null)
                return NotFound();

            movcudDers.DersAdi = ders.DersAdi;
            movcudDers.Sinif = ders.Sinif;
            movcudDers.MuellimAdi = ders.MuellimAdi;
            movcudDers.MuellimSoyadi = ders.MuellimSoyadi;

            await _context.SaveChangesAsync();

            return RedirectToAction("Dersler");
        }

        [HttpGet]
        public async Task<IActionResult> SagirdRedakte(int id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var sagird = await _context.Sagirdler
                .FirstOrDefaultAsync(s => s.Nomresi == id);

            if (sagird == null)
                return NotFound();

            return View(sagird);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SagirdRedakte(Sagird sagird)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(sagird);

            _context.Sagirdler.Update(sagird);

            await _context.SaveChangesAsync();

            return RedirectToAction("Sagirdler");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDers(string id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var ders = await _context.Dersler.FindAsync(id);

            if (ders == null)
                return NotFound();

            _context.Dersler.Remove(ders);

            await _context.SaveChangesAsync();

            return RedirectToAction("Dersler");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SagirdSil(int id)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var sagird = await _context.Sagirdler
                .FirstOrDefaultAsync(s => s.Nomresi == id);

            if (sagird == null)
                return NotFound();

            _context.Sagirdler.Remove(sagird);

            await _context.SaveChangesAsync();

            return RedirectToAction("Sagirdler");
        }

        [HttpGet]
        public async Task<IActionResult> ImtahanSil(
    string dersKodu,
    int sagirdNomresi,
    DateTime imtahanTarixi)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var imtahan = await _context.Imtahanlar
                .Include(x => x.Ders)
                .Include(x => x.Sagird)
                .FirstOrDefaultAsync(x =>
                    x.DersKodu == dersKodu &&
                    x.SagirdNomresi == sagirdNomresi &&
                    x.ImtahanTarixi == imtahanTarixi.Date);

            if (imtahan == null)
                return NotFound();

            return View(imtahan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImtahanSilTesdiq(string dersKodu, int sagirdNomresi, DateTime imtahanTarixi)
        {
            var username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Account");

            var imtahan = await _context.Imtahanlar.FirstOrDefaultAsync(x =>
                x.DersKodu == dersKodu &&
                x.SagirdNomresi == sagirdNomresi &&
                x.ImtahanTarixi == imtahanTarixi.Date);

            if (imtahan == null)
                return NotFound();

            _context.Imtahanlar.Remove(imtahan);

            await _context.SaveChangesAsync();

            return RedirectToAction("Imtahanlar");
        }


    }
}