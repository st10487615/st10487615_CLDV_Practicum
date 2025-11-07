using st10487615.Shared.Models;
using st10487615.Mvc.Data;
using Microsoft.EntityFrameworkCore;

namespace st10487615.Mvc.Repositories
{
    public class ProcessedEventRepository
    {
        private readonly DBContext _db;
        public ProcessedEventRepository(DBContext db) => _db = db;

        public async Task<IEnumerable<ProcessedEvent>> GetLatestAsync(int limit = 100)
            => await _db.ProcessedEvents.OrderByDescending(e => e.ProcessedAt).Take(limit).AsNoTracking().ToListAsync();
    }

}
