using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Booking
{
    public class ConfirmModel : PageModel
    {
        private readonly AppDbContext _context;

        public ConfirmModel(AppDbContext context)
        {
            _context = context;
        }

        public Appointment? Appointment { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Appointment = await _context.Appointments
                .Include(a => a.Service)
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (Appointment == null)
                return NotFound();

            return Page();
        }
    }
}
