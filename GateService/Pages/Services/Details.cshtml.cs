using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Services
{
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;

        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }

        public Service? Service { get; set; }
        public bool IsAuthenticated => HttpContext.Session.GetInt32("UserId").HasValue;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
            if (Service == null)
                return NotFound();
            return Page();
        }
    }
}
