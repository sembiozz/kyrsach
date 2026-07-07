using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Admin
{
    public class PaymentsModel : PageModel
    {
        private readonly AppDbContext _context;

        public PaymentsModel(AppDbContext context)
        {
            _context = context;
        }

        public string? UserRole => HttpContext.Session.GetString("UserRole");
        public List<GateService.Models.Payment> Payments { get; set; } = new();

        public async Task OnGetAsync()
        {
            if (UserRole != "Admin") return;
            Payments = await _context.Payments
                .Include(p => p.Appointment).ThenInclude(a => a!.User)
                .Include(p => p.Appointment).ThenInclude(a => a!.Service)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnGetDeleteAsync(int id)
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null) { _context.Payments.Remove(payment); await _context.SaveChangesAsync(); TempData["Success"] = "Платеж удален"; }
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetRefundAsync(int id)
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null) { payment.Status = "Возврат"; await _context.SaveChangesAsync(); TempData["Success"] = "Оформлен возврат"; }
            return RedirectToPage();
        }
    }
}
