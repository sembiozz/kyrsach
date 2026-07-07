using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Account
{
    public class ProfileModel : PageModel
    {
        private readonly AppDbContext _context;

        public ProfileModel(AppDbContext context)
        {
            _context = context;
        }

        public User? CurrentUser { get; set; }
        public List<Appointment> Appointments { get; set; } = new();
        public List<GateService.Models.Payment> Payments { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return Page();

            CurrentUser = await _context.Users.FindAsync(userId.Value);
            if (CurrentUser == null) return Page();

            Appointments = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.UserId == userId.Value)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            Payments = await _context.Payments
                .Include(p => p.Appointment)
                .Where(p => p.Appointment != null && p.Appointment.UserId == userId.Value)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostEditAppointmentAsync(int appointmentId, DateTime newDate)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue) return RedirectToPage("/Account/Login");

            var apt = await _context.Appointments.FirstOrDefaultAsync(a => a.Id == appointmentId && a.UserId == userId.Value);
            if (apt == null)
            {
                TempData["Error"] = "Запись не найдена";
                return RedirectToPage();
            }

            var existing = await _context.Appointments
                .AnyAsync(a => a.ServiceId == apt.ServiceId && a.AppointmentDate.Date == newDate.Date && a.Id != appointmentId);
            if (existing)
            {
                TempData["Error"] = "Эта дата уже занята. Выберите другую.";
                return RedirectToPage();
            }

            apt.AppointmentDate = newDate;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Дата записи изменена";
            return RedirectToPage();
        }
    }
}
