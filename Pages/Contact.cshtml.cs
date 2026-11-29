using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    public class ContactModel : PageModel
    {
        private readonly ILogger<ContactModel> _logger;

        public ContactModel(ILogger<ContactModel> logger)
        {
            _logger = logger;
        }

        [BindProperty]
        public ContactMessage Input { get; set; } = new();

        public IEnumerable<SelectListItem> Subjects =>
            Portfolio.ContactSubjects.Select(subject => new SelectListItem(subject, subject));

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // TODO: envoyer par e-mail
            _logger.LogInformation("Yeni mesaj: {Name} <{Email}> - {Subject}",
                Input.Name, Input.Email, Input.Subject);

            TempData["ContactSuccess"] = Input.Name;
            return RedirectToPage();
        }
    }
}
