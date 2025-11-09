using mealmate.Data;
using mealmate.Models;
using Microsoft.EntityFrameworkCore;

namespace mealmate.Services
{
    public class PantryService : IPantryService
    {
        private readonly ApplicationDbContext _db;
        public PantryService(ApplicationDbContext db) => _db = db;

        public async Task<IEnumerable<PantryItem>> GetPantryItemsByUserIdAsync(string userId)
            => await _db.PantryItems
                .Where(p => p.UserId == userId)
                .ToListAsync();

        public async Task AddPantryItemAsync(PantryItem item)
        {
            _db.PantryItems.Add(item);
            await _db.SaveChangesAsync();
        }
        
        public async Task<IEnumerable<PantryItem>> GetItemsByUserAndTypeAsync(string userId, PantryItemType type)
        {
            return await _db.PantryItems
                .Where(p => p.UserId == userId && p.Type == type)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task DeletePantryItemAsync(int id, string userId)
        {
            var item = await _db.PantryItems.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
            if (item != null)
            {
                _db.PantryItems.Remove(item);
                await _db.SaveChangesAsync();
            }
        }
        
        public async Task<PantryItem?> GetPantryItemByNameAsync(string name, string userId)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;

            var lowered = name.Trim().ToLowerInvariant();
            return await _db.PantryItems
                .FirstOrDefaultAsync(p => p.UserId == userId && p.Name.ToLower() == lowered);
        }
        
        public async Task<PantryItem?> GetPantryItemByIdAsync(int id)
            => await _db.PantryItems.FirstOrDefaultAsync(p => p.Id == id);

      
        public async Task UpdatePantryItemAsync(PantryItem item)
        {
            _db.PantryItems.Update(item);
            await _db.SaveChangesAsync();
        }
        
        
    }
}