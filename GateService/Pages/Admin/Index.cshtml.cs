using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GateService.Data;

namespace GateService.Pages.Admin
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        public string? UserRole => HttpContext.Session.GetString("UserRole");
        public int UserCount { get; set; }
        public int AppointmentCount { get; set; }
        public int ServiceCount { get; set; }
        public decimal TotalRevenue { get; set; }

        public async Task OnGetAsync()
        {
            if (UserRole != "Admin") return;
            UserCount = await _context.Users.CountAsync();
            AppointmentCount = await _context.Appointments.CountAsync();
            ServiceCount = await _context.Services.CountAsync();
            TotalRevenue = await _context.Payments.SumAsync(p => p.Amount);
        }
    }
}
