using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using catering_mvc.Data;
using catering_mvc.Models;

namespace catering_mvc.Controllers
{
    public class MenusController : Controller
    {
        private readonly AppDbContext _context;

        public MenusController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Menus
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Meniji.Include(m => m.Paket);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Menus/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meni = await _context.Meniji
                .Include(m => m.Paket)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (meni == null)
            {
                return NotFound();
            }

            return View(meni);
        }

        // GET: Menus/Create
        public IActionResult Create()
        {
            ViewData["PaketId"] = new SelectList(_context.Paketi, "Id", "Naziv");
            return View();
        }

        // POST: Menus/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Naziv,Opis,CijenaPoOsobi,MinimalniBrojOsoba,Predjelo,GlavnoJelo,Desert,Pice,PaketId")] Meni meni)
        {
            if (ModelState.IsValid)
            {
                _context.Add(meni);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PaketId"] = new SelectList(_context.Paketi, "Id", "Naziv", meni.PaketId);
            return View(meni);
        }

        // GET: Menus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meni = await _context.Meniji.FindAsync(id);
            if (meni == null)
            {
                return NotFound();
            }
            ViewData["PaketId"] = new SelectList(_context.Paketi, "Id", "Naziv", meni.PaketId);
            return View(meni);
        }

        // POST: Menus/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Naziv,Opis,CijenaPoOsobi,MinimalniBrojOsoba,Predjelo,GlavnoJelo,Desert,Pice,PaketId")] Meni meni)
        {
            if (id != meni.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(meni);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MeniExists(meni.Id))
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
            ViewData["PaketId"] = new SelectList(_context.Paketi, "Id", "Naziv", meni.PaketId);
            return View(meni);
        }

        // GET: Menus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var meni = await _context.Meniji
                .Include(m => m.Paket)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (meni == null)
            {
                return NotFound();
            }

            return View(meni);
        }

        // POST: Menus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var meni = await _context.Meniji.FindAsync(id);
            if (meni != null)
            {
                _context.Meniji.Remove(meni);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Menus/PremiumMenus - Dodatna akcija 1
        public async Task<IActionResult> PremiumMenus()
        {
            var premiumMenus = await _context.Meniji
                .Include(m => m.Paket)
                .Where(m => m.CijenaPoOsobi > 50)
                .OrderByDescending(m => m.CijenaPoOsobi)
                .ToListAsync();

            return View(premiumMenus);
        }

        // GET: Menus/SearchByName - Dodatna akcija 2
        public async Task<IActionResult> SearchByName(string searchTerm)
        {
            ViewData["CurrentFilter"] = searchTerm;

            var menus = from m in _context.Meniji.Include(x => x.Paket)
                       select m;

            if (!String.IsNullOrEmpty(searchTerm))
            {
                menus = menus.Where(s => s.Naziv.Contains(searchTerm) 
                                      || s.Opis.Contains(searchTerm)
                                      || s.GlavnoJelo.Contains(searchTerm)
                                      || s.Predjelo.Contains(searchTerm)
                                      || s.Desert.Contains(searchTerm));
            }

            return View(await menus.ToListAsync());
        }

        private bool MeniExists(int id)
        {
            return _context.Meniji.Any(e => e.Id == id);
        }
    }
}