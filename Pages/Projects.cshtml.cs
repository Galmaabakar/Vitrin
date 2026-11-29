using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    public class ProjectsModel : PageModel
    {
        public List<Project> Projects => Portfolio.Projects;

        public IEnumerable<string> Tags =>
            Projects.SelectMany(p => p.Tags).Distinct().Order();

        public void OnGet()
        {
        }
    }
}
