using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Admin
{
    public class AppointmentsModel : PageModel
    {
        private readonly AppDbContext _context;

        public AppointmentsModel(AppDbContext context)
        {
            _context = context;
        }

        public string? UserRole => HttpContext.Session.GetString("UserRole");
        public List<Appointment> Appointments { get; set; } = new();
        public bool ShowForm => EditId.HasValue;
        public SelectList? UsersList { get; set; }
        public SelectList? ServicesList { get; set; }

        [BindProperty]
        public AppointmentInput Input { get; set; } = new();
        public int? EditId { get; set; }

        public async Task OnGetAsync(int? editId)
        {
            if (UserRole != "Admin") return;
            EditId = editId;
            await LoadData();
            if (editId.HasValue)
            {
                var apt = await _context.Appointments.FindAsync(editId.Value);
                if (apt != null)
                {
                    Input.UserId = apt.UserId;
                    Input.ServiceId = apt.ServiceId;
                    Input.AppointmentDate = apt.AppointmentDate;
                    Input.Status = apt.Status;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            if (!ModelState.IsValid) { await LoadData(); return Page(); }

            if (EditId.HasValue)
            {
                var apt = await _context.Appointments.FindAsync(EditId.Value);
                if (apt != null)
                {
                    apt.UserId = Input.UserId;
                    apt.ServiceId = Input.ServiceId;
                    apt.AppointmentDate = Input.AppointmentDate;
                    apt.Status = Input.Status;
                    TempData["Success"] = "Запись обновлена";
                }
            }
            else
            {
                _context.Appointments.Add(new Appointment
                {
                    UserId = Input.UserId,
                    ServiceId = Input.ServiceId,
                    AppointmentDate = Input.AppointmentDate,
                    Status = Input.Status
                });
                TempData["Success"] = "Запись добавлена";
            }
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetDeleteAsync(int id)
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            var apt = await _context.Appointments.FindAsync(id);
            if (apt != null) { _context.Appointments.Remove(apt); await _context.SaveChangesAsync(); TempData["Success"] = "Запись удалена"; }
            return RedirectToPage();
        }

        private async Task LoadData()
        {
            Appointments = await _context.Appointments.Include(a => a.User).Include(a => a.Service).OrderByDescending(a => a.AppointmentDate).ToListAsync();
            UsersList = new SelectList(await _context.Users.ToListAsync(), "Id", "Email");
            ServicesList = new SelectList(await _context.Services.ToListAsync(), "Id", "Name");
        }
    }

    public class AppointmentInput
    {
        public int UserId { get; set; }
        public int ServiceId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Подтверждено";
    }
}
