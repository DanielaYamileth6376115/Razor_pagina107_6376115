using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Razor_Pag107.Pages
{
    public class Index1Model : PageModel
    {
       
            [BindProperty(SupportsGet = true)]
            public string? Nombre { get; set; }
            public void OnGet()
            {
                if (string.IsNullOrWhiteSpace(Nombre))
                {
                    Nombre = "Empleado 1";
                }
            }
        }
    }
