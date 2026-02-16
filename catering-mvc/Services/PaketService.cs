using catering_mvc.Data;
using catering_mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace catering_mvc.Services
{
    public class PaketService : IPaketService
    {
        private readonly AppDbContext _context;

        public PaketService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Paket>> GetAllPackagesAsync()
        {
            return await _context.Paketi
                .Include(p => p.Meniji)
                .OrderBy(p => p.Naziv)
                .ToListAsync();
        }

        public async Task<Paket?> GetPackageByIdAsync(int id)
        {
            return await _context.Paketi.FindAsync(id);
        }

        public async Task<Paket?> GetPackageWithMenusAsync(int id)
        {
            return await _context.Paketi
                .Include(p => p.Meniji)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task CreatePackageAsync(Paket paket)
        {
            _context.Paketi.Add(paket);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePackageAsync(Paket paket)
        {
            _context.Update(paket);
            await _context.SaveChangesAsync();
        }

        public async Task DeletePackageAsync(int id)
        {
            var paket = await GetPackageWithMenusAsync(id);
            if (paket != null)
            {
                _context.Paketi.Remove(paket);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> PackageExistsAsync(int id)
        {
            return await _context.Paketi.AnyAsync(p => p.Id == id);
        }

        public async Task<bool> CanDeletePackageAsync(int id)
        {
            var menusCount = await _context.Meniji.CountAsync(m => m.PaketId == id);
            return menusCount == 0;
        }
    }
}