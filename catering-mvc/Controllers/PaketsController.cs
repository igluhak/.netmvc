using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using catering_mvc.Data;
using catering_mvc.Models;

namespace catering_mvc.Controllers
{
    public class PaketsController : Controller
    {
        private readonly AppDbContext _context;

        public PaketsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Pakets
        public async Task<IActionResult> Index()
        {
            return View(await _context.Paketi.Include(p => p.Meniji).ToListAsync());
        }

        // GET: Pakets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paket = await _context.Paketi
                .Include(p => p.Meniji)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paket == null)
            {
                return NotFound();
            }

            return View(paket);
        }

        // GET: Pakets/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Pakets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Naziv,Opis,BrojMenija,DodatneUsluge")] Paket paket)
        {
            if (ModelState.IsValid)
            {
                _context.Add(paket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(paket);
        }

        // GET: Pakets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paket = await _context.Paketi.FindAsync(id);
            if (paket == null)
            {
                return NotFound();
            }
            return View(paket);
        }

        // POST: Pakets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Naziv,Opis,BrojMenija,DodatneUsluge")] Paket paket)
        {
            if (id != paket.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paket);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaketExists(paket.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(paket);
        }

        // GET: Pakets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paket = await _context.Paketi
                .Include(p => p.Meniji)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (paket == null)
            {
                return NotFound();
            }

            return View(paket);
        }

        // POST: Pakets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paket = await _context.Paketi.FindAsync(id);
            if (paket != null)
            {
                _context.Paketi.Remove(paket);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaketExists(int id)
        {
            return _context.Paketi.Any(e => e.Id == id);
        }
    }
}