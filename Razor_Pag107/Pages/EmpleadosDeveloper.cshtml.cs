using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Razor_Pag107.Data;
using Razor_Pag107.Pages.Models;

namespace Razor_Pag107.Pages
{
    public class EmpleadosDeveloperModel : PageModel
    {
        private readonly Razor_Pag107Context _context;

        public EmpleadosDeveloperModel(Razor_Pag107Context context)
        {
            _context = context;
        }

        public List<EmpleadoDeveloper> ListaDevelopers { get; set; } = new List<EmpleadoDeveloper>();

        public void OnGet()
        {
            ListaDevelopers = _context.EmpleadoDeveloper.ToList();
        }
    }
}