using Microsoft.AspNetCore.Mvc;
using st10487615.Mvc.Repositories;

namespace st10487615.Mvc.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ProcessedEventRepository _repo;
        public ReportsController(ProcessedEventRepository repo) => _repo = repo;

        public async Task<IActionResult> Index(int limit = 50)
        {
            var items = await _repo.GetLatestAsync(limit);
            return View(items);
        }

        [HttpGet("api/processeddata")]
        public async Task<IActionResult> ApiGet(int limit = 50) => Ok(await _repo.GetLatestAsync(limit));
    }
}
