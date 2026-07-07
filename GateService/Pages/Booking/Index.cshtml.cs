using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Booking
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public BookingInput Input { get; set; } = new();

        public List<Service> Services { get; set; } = new();
        public SelectList? ServicesList { get; set; }
        public Service? SelectedService { get; set; }
        public bool IsAuthenticated => UserId.HasValue;
        public int? UserId => HttpContext.Session.GetInt32("UserId");
        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync(int? serviceId)
        {
            var services = await _context.Services.ToListAsync();
            ServicesList = new SelectList(services, "Id", "Name", serviceId);
            if (serviceId.HasValue)
            {
                Input.ServiceId = serviceId.Value;
                SelectedService = await _context.Services.FindAsync(serviceId.Value);
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!IsAuthenticated)
            {
                return RedirectToPage("/Account/Login");
            }

            if (!ModelState.IsValid)
            {
                await LoadServices();
                return Page();
            }

            var userId = UserId!.Value;

            var existing = await _context.Appointments
                .AnyAsync(a => a.ServiceId == Input.ServiceId && a.AppointmentDate.Date == Input.AppointmentDate.Date);
            if (existing)
            {
                ErrorMessage = "Эта дата уже занята. Пожалуйста, выберите другую дату.";
                await LoadServices();
                return Page();
            }

            var appointment = new Appointment
            {
                UserId = userId,
                ServiceId = Input.ServiceId,
                AppointmentDate = Input.AppointmentDate,
                Status = "Подтверждено"
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Вы успешно записаны на услугу! Дождитесь подтверждения.";
            return RedirectToPage("/Booking/Confirm", new { id = appointment.Id });
        }

        private async Task LoadServices()
        {
            var services = await _context.Services.ToListAsync();
            ServicesList = new SelectList(services, "Id", "Name", Input.ServiceId);
            SelectedService = await _context.Services.FindAsync(Input.ServiceId);
        }

        public async Task<JsonResult> OnGetBookedDatesAsync(string month, int serviceId)
        {
            var parts = month.Split('-');
            if (parts.Length != 2 || !int.TryParse(parts[0], out var year) || !int.TryParse(parts[1], out var mon))
                return new JsonResult(new List<string>());

            var dates = await _context.Appointments
                .Where(a => a.ServiceId == serviceId && a.AppointmentDate.Year == year && a.AppointmentDate.Month == mon)
                .Select(a => a.AppointmentDate.Date)
                .ToListAsync();

            var dateStrings = dates.Select(d => d.ToString("yyyy-MM-dd")).ToList();
            return new JsonResult(dateStrings);
        }
    }

    public class BookingInput
    {
        public int ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
    }
}
