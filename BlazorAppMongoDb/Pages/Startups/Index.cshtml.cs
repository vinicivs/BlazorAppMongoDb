using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BlazorAppMongoDb.Models;
using BlazorAppMongoDb.Services;

namespace BlazorAppMongoDb.Pages.Startups
{
    public class IndexModel : PageModel
    {
        private readonly StartupsService _startupsService;

        public IndexModel(StartupsService startupsService) => _startupsService = startupsService;

        public IList<Startup> Startups { get; set; } = new List<Startup>();

        public async Task OnGetAsync()
        {
            Startups = await _startupsService.GetAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(string id)
        {
            await _startupsService.RemoveAsync(id);
            return RedirectToPage();
        }
    }
}
