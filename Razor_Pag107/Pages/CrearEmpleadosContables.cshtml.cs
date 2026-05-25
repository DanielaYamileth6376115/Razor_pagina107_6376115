using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Razor_Pag107.Data;
using Razor_Pag107.Pages.Models;

namespace Razor_Pag107.Pages
{
    public class CrearEmpleadosContablesModel : PageModel
    {
        private readonly Razor_Pag107.Data.Razor_Pag107Context _context;

        public CrearEmpleadosContablesModel(Razor_Pag107.Data.Razor_Pag107Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public EmpleadosContables EmpleadosContables { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.EmpleadosContables.Add(EmpleadosContables);
            await _context.SaveChangesAsync();

            return RedirectToPage("/EmpleadosContables");
        }
    }
}
