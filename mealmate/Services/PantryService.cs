using mealmate.Data;
using mealmate.Models;
using Microsoft.EntityFrameworkCore;

namespace mealmate.Services
{
    public class PantryService : IPantryService
    {
        private readonly ApplicationDbContext _db;
        public PantryService(ApplicationDbContext db) => _db = db;

        public async Task<IEnumerable<PantryItem>> GetForUserAsync(string userId)
            => await _db.PantryItems
                .Where(p => p.UserId == userId)
                .ToListAsync();

        public async Task AddAsync(PantryItem item)
        {
            _db.PantryItems.Add(item);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id, string userId)
        {
            var item = await _db.PantryItems.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
            if (item != null)
            {
                _db.PantryItems.Remove(item);
                await _db.SaveChangesAsync();
            }
        }
    }
}