using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GateService.Data;
using GateService.Models;

namespace GateService.Pages.Admin
{
    public class UsersModel : PageModel
    {
        private readonly AppDbContext _context;

        public UsersModel(AppDbContext context)
        {
            _context = context;
        }

        public string? UserRole => HttpContext.Session.GetString("UserRole");
        public List<User> Users { get; set; } = new();
        public bool ShowForm => EditId.HasValue;

        [BindProperty]
        public UserInput Input { get; set; } = new();
        public int? EditId { get; set; }

        public async Task OnGetAsync(int? editId)
        {
            if (UserRole != "Admin") return;
            EditId = editId;
            Users = await _context.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
            if (editId.HasValue)
            {
                var user = await _context.Users.FindAsync(editId.Value);
                if (user != null)
                {
                    Input.FirstName = user.FirstName;
                    Input.Patronymic = user.Patronymic;
                    Input.Email = user.Email;
                    Input.Phone = user.Phone;
                    Input.Role = user.Role;
                }
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            if (!ModelState.IsValid) { Users = await _context.Users.ToListAsync(); return Page(); }

            if (EditId.HasValue)
            {
                var user = await _context.Users.FindAsync(EditId.Value);
                if (user != null)
                {
                    user.FirstName = Input.FirstName;
                    user.Patronymic = Input.Patronymic;
                    user.Email = Input.Email;
                    user.Phone = Input.Phone;
                    user.Role = Input.Role;
                    if (!string.IsNullOrEmpty(Input.Password))
                        user.Password = Input.Password;
                    TempData["Success"] = "Пользователь обновлен";
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnGetDeleteAsync(int id)
        {
            if (UserRole != "Admin") return RedirectToPage("/Index");
            var user = await _context.Users.FindAsync(id);
            if (user != null) { _context.Users.Remove(user); await _context.SaveChangesAsync(); TempData["Success"] = "Пользователь удален"; }
            return RedirectToPage();
        }
    }

    public class UserInput
    {
        [Required(ErrorMessage = "Введите имя")]
        [Display(Name = "Имя")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Введите отчество")]
        [Display(Name = "Отчество")]
        public string Patronymic { get; set; }

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Пароль")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Введите телефон")]
        [Phone]
        [Display(Name = "Телефон")]
        public string Phone { get; set; }

        [Required]
        [Display(Name = "Роль")]
        public string Role { get; set; } = "User";
    }
}
