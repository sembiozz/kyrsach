using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Payment
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PaymentInput Input { get; set; } = new();

        public SelectList? AppointmentsList { get; set; }
        public bool IsAuthenticated => HttpContext.Session.GetInt32("UserId").HasValue;
        private int? UserId => HttpContext.Session.GetInt32("UserId");

        public async Task OnGetAsync(int? appointmentId)
        {
            if (!IsAuthenticated) return;

            var appointments = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.UserId == UserId!.Value)
                .ToListAsync();

            AppointmentsList = new SelectList(appointments, "Id", "Service.Name", appointmentId);
            if (appointmentId.HasValue)
            {
                var apt = await _context.Appointments.FindAsync(appointmentId.Value);
                if (apt != null)
                {
                    Input.AppointmentId = apt.Id;
                    Input.Amount = apt.Service?.Price ?? 0;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!IsAuthenticated)
                return RedirectToPage("/Account/Login");

            if (!ModelState.IsValid)
            {
                await LoadAppointments();
                return Page();
            }

            var receiptNumber = "REC-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-") + Random.Shared.Next(100, 999);

            var payment = new GateService.Models.Payment
            {
                AppointmentId = Input.AppointmentId,
                Amount = Input.Amount,
                PaymentDate = DateTime.Now,
                ReceiptNumber = receiptNumber,
                Status = "Оплачено"
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Оплата прошла успешно! Чек и гарантия сформированы.";
            return RedirectToPage("/Payment/Receipt", new { id = payment.Id });
        }

        private async Task LoadAppointments()
        {
            if (!IsAuthenticated) return;
            var appointments = await _context.Appointments
                .Include(a => a.Service)
                .Where(a => a.UserId == UserId!.Value)
                .ToListAsync();
            AppointmentsList = new SelectList(appointments, "Id", "Service.Name", Input.AppointmentId);
        }
    }

    public class PaymentInput
    {
        [Required(ErrorMessage = "Выберите запись")]
        [Display(Name = "Запись")]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "Введите сумму")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Сумма должна быть больше 0")]
        [Display(Name = "Сумма (BYN)")]
        public decimal Amount { get; set; }
    }
}
