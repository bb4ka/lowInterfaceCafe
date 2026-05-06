using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPagesMovie.Models; 
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace RazorPagesMovie.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly StreetcafeContext _context;

        public LoginModel(StreetcafeContext context)
        {
            _context = context;
        }

        [BindProperty]
        [Required(ErrorMessage = "Выберите роль")]
        public string Role { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Логин обязателен")]
        public string Login { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Пароль обязателен")]
        public string Password { get; set; } = string.Empty;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var user = _context.Users
                .FirstOrDefault(u => u.Login == Login && u.Password == Password && u.Role == Role);

            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Неверный логин, пароль или роль");
                return Page();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Login),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.UserId.ToString())
            };

            if (user.ClientId.HasValue)
                claims.Add(new Claim("ClientId", user.ClientId.Value.ToString()));

            if (user.AdminId.HasValue)
                claims.Add(new Claim("AdminId", user.AdminId.Value.ToString()));

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToPage("/Index");
        }
    }
}