using catering_mvc.Models;

namespace catering_mvc.Services
{
    public interface IMeniService
    {
        Task<IEnumerable<Meni>> GetAllMenusAsync();
        Task<Meni?> GetMenuByIdAsync(int id);
        Task<IEnumerable<Meni>> GetPremiumMenusAsync();
        Task<IEnumerable<Meni>> SearchMenusByNameAsync(string searchTerm);
        Task<IEnumerable<Meni>> GetMenusByPackageAsync(int paketId);
        Task CreateMenuAsync(Meni meni);
        Task UpdateMenuAsync(Meni meni);
        Task DeleteMenuAsync(int id);
        Task<bool> MenuExistsAsync(int id);
    }
}