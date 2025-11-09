using mealmate.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace mealmate.Services
{
    public interface IPantryService
    {
        Task<IEnumerable<PantryItem>> GetPantryItemsByUserIdAsync(string userId);
        Task AddPantryItemAsync(PantryItem item);
        Task<PantryItem?> GetPantryItemByNameAsync(string name, string userId);
        Task<IEnumerable<PantryItem>> GetItemsByUserAndTypeAsync(string userId, PantryItemType type);

        Task<PantryItem?> GetPantryItemByIdAsync(int id);
        Task UpdatePantryItemAsync(PantryItem item);
        Task DeletePantryItemAsync(int id, string userId);
    }
}