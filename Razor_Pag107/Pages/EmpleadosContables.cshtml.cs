using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Razor_Pag107.Data;
using Razor_Pag107.Pages.Models;

namespace Razor_Pag107.Pages
{
    public class EmpleadosContablesModel : PageModel
    {
        private readonly Razor_Pag107Context _context;

        public EmpleadosContablesModel(Razor_Pag107Context context)
        {
            _context = context;
        }

        public List<EmpleadosContables> ListaEmpleadosContables { get; set; } = new List<EmpleadosContables>();

        public void OnGet()
        {
            
            ListaEmpleadosContables = _context.EmpleadosContables.ToList();
        }
    }
}