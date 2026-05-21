using DijitalVeresiye.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DijitalVeresiye.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Auth/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("KullaniciAd") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        public async Task<IActionResult> Login(string kullaniciAd, string sifre)
        {
            var kullanici = await _context.Kullanici
                .Include(k => k.KullaniciRolleri)
                    .ThenInclude(kr => kr.Rol)
                .FirstOrDefaultAsync(k => k.KullaniciAd == kullaniciAd && k.KullaniciSifre == sifre);

            if (kullanici == null)
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı.";
                return View();
            }

            var rol = kullanici.KullaniciRolleri.FirstOrDefault()?.Rol?.RolAdi ?? "Musteri";

            HttpContext.Session.SetInt32("KullaniciId", kullanici.KullaniciId);
            HttpContext.Session.SetString("KullaniciAd", kullanici.KullaniciAd);
            HttpContext.Session.SetString("KullaniciRol", rol);

            return RedirectToAction("Index", "Home");

        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}