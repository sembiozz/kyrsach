using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Admin
{
    public class ServicesModel : PageModel
    {
        private readonly AppDbContext _context;

        public ServicesModel(AppDbContext context)
        {
            _context = context;
        }

        public string? UserRole => HttpContext.Session.GetString("UserRole");
        public List<Service> Services { get; set; } = new();
        public bool ShowForm => EditId.HasValue;

        [BindProperty]
        public ServiceInput Input { get; set; } = new();
        public int? EditId { get; set; }

        public async Task OnGetAsync(int? editId)
        {
            if (UserRole != "Admin") return;
            EditId = editId;
            Services = await _context.Services.ToListAsync();
            if (editId.HasValue)
            {
                var service = await _context.Services.FindAsync(editId.Value);
                if (service != null)
                {
                    Input.Name = service.Name;
                    Input.Description = service.Description;
                    Input.Price = service.Price;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            if (!ModelState.IsValid)
            {
                Services = await _context.Services.ToListAsync();
                return Page();
            }

            if (EditId.HasValue)
            {
                var service = await _context.Services.FindAsync(EditId.Value);
                if (service != null)
                {
                    service.Name = Input.Name;
                    service.Description = Input.Description;
                    service.Price = Input.Price;
                    TempData["Success"] = "Услуга обновлена";
                }
            }
            else
            {
                _context.Services.Add(new Service
                {
                    Name = Input.Name,
                    Description = Input.Description,
                    Price = Input.Price
                });
                TempData["Success"] = "Услуга добавлена";
            }
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetDeleteAsync(int id)
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                _context.Services.Remove(service);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Услуга удалена";
            }
            return RedirectToPage();
        }
    }

    public class ServiceInput
    {
        [Required(ErrorMessage = "Введите название")]
        [Display(Name = "Название услуги")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Введите описание")]
        [Display(Name = "Описание")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Введите стоимость")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Стоимость должна быть больше 0")]
        [Display(Name = "Стоимость (BYN)")]
        public decimal Price { get; set; }
    }
}
