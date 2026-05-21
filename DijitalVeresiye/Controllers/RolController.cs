using DijitalVeresiye.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DijitalVeresiye.Controllers
{
    public class RolController : Controller
    {
        private readonly AppDbContext _context;

        public RolController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin")
                return RedirectToAction("Index", "Home");

            var roller = await _context.Rol.ToListAsync();
            return View(roller);
        }
        public async Task<IActionResult> Sil(int id)
        {
            if (HttpContext.Session.GetString("KullaniciAd") == null)
                return RedirectToAction("Login", "Auth");

            var rol = HttpContext.Session.GetString("KullaniciRol");
            if (rol != "Admin")
                return RedirectToAction("Index", "Home");

            var silinecekRol = await _context.Rol.FindAsync(id);
            if (silinecekRol == null)
                return RedirectToAction("Index");

            _context.Rol.Remove(silinecekRol);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}