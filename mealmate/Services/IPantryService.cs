using mealmate.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace mealmate.Services
{
    public interface IPantryService
    {
        Task<IEnumerable<PantryItem>> GetForUserAsync(string userId);
        Task AddAsync(PantryItem item);
        Task DeleteAsync(int id, string userId);
    }
}