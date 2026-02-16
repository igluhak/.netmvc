using catering_mvc.Models;

namespace catering_mvc.Services
{
    public interface IPaketService
    {
        Task<IEnumerable<Paket>> GetAllPackagesAsync();
        Task<Paket?> GetPackageByIdAsync(int id);
        Task<Paket?> GetPackageWithMenusAsync(int id);
        Task CreatePackageAsync(Paket paket);
        Task UpdatePackageAsync(Paket paket);
        Task DeletePackageAsync(int id);
        Task<bool> PackageExistsAsync(int id);
        Task<bool> CanDeletePackageAsync(int id);
    }
}