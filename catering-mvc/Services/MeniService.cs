using catering_mvc.Data;
using catering_mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace catering_mvc.Services
{
    public class MeniService : IMeniService
    {
        private readonly AppDbContext _context;

        public MeniService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Meni>> GetAllMenusAsync()
        {
            return await _context.Meniji
                .Include(m => m.Paket)
                .OrderBy(m => m.Naziv)
                .ToListAsync();
        }

        public async Task<Meni?> GetMenuByIdAsync(int id)
        {
            return await _context.Meniji
                .Include(m => m.Paket)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IEnumerable<Meni>> GetPremiumMenusAsync()
        {
            return await _context.Meniji
                .Include(m => m.Paket)
                .Where(m => m.CijenaPoOsobi > 50)
                .OrderByDescending(m => m.CijenaPoOsobi)
                .ToListAsync();
        }

        public async Task<IEnumerable<Meni>> SearchMenusByNameAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllMenusAsync();
            }

            return await _context.Meniji
                .Include(m => m.Paket)
                .Where(m => m.Naziv.Contains(searchTerm) ||
                           m.Opis.Contains(searchTerm) ||
                           m.GlavnoJelo.Contains(searchTerm) ||
                           m.Predjelo.Contains(searchTerm) ||
                           m.Desert.Contains(searchTerm))
                .OrderBy(m => m.Naziv)
                .ToListAsync();
        }

        public async Task<IEnumerable<Meni>> GetMenusByPackageAsync(int paketId)
        {
            return await _context.Meniji
                .Include(m => m.Paket)
                .Where(m => m.PaketId == paketId)
                .OrderBy(m => m.CijenaPoOsobi)
                .ToListAsync();
        }

        public async Task CreateMenuAsync(Meni meni)
        {
            _context.Meniji.Add(meni);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateMenuAsync(Meni meni)
        {
            _context.Update(meni);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteMenuAsync(int id)
        {
            var meni = await _context.Meniji.FindAsync(id);
            if (meni != null)
            {
                _context.Meniji.Remove(meni);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> MenuExistsAsync(int id)
        {
            return await _context.Meniji.AnyAsync(m => m.Id == id);
        }
    }
}