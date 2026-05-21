using System.Diagnostics;
using DijitalVeresiye.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DijitalVeresiye.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");

            if (rol == "Yetkili")
            {
                var musteriler = await _context.KullaniciRolleri
                    .Include(kr => kr.Kullanici)
                    .Include(kr => kr.Rol)
                    .Where(kr => kr.Rol.RolAdi == "Musteri")
                    .Select(kr => kr.Kullanici)
                    .ToListAsync();

                var islemTipleri = await _context.IslemTipi.ToListAsync();
                var urunler = await _context.Urun.Include(u => u.Kategori).ToListAsync();

                ViewBag.Musteriler = musteriler;
                ViewBag.IslemTipleri = islemTipleri;
                ViewBag.Urunler = urunler;
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}