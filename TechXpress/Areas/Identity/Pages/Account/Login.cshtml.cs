
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace TechXpress.Areas.Identity.Pages.Account
{
    // مسؤول عن استقبال بيانات المستخدم وتنفيذ تسجيل الدخول
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public LoginModel(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();

        // البيانات التي يدخلها المستخدم في نموذج تسجيل الدخول
        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;
            [Required]
            [DataType(DataType.Password)]
public string Password { get; set; } = string.Empty;
            public bool RememberMe { get; set; }
        }

        public void OnGet()
        {
        }

        // التحقق من بيانات المستخدم ومحاولة تسجيل دخوله
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _signInManager.PasswordSignInAsync(
                Input.Email,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: false);

            if (result.Succeeded)
                return RedirectToPage("/Index", new { area = "" });

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return Page();
        }
    }
}
