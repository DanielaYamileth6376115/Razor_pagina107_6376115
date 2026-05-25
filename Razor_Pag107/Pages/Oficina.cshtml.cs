using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Razor_Pag107.Data;
using Razor_Pag107.Pages.Models;

namespace Razor_Pag107.Pages
{
    public class OficinaModel : PageModel
    {
        private readonly Razor_Pag107Context _context;

        public OficinaModel(Razor_Pag107Context context)
        {
            _context = context;
        }

        // Propiedad que almacena las oficinas que se pintarán en el HTML
        public List<Oficina> ListaOficinas { get; set; } = new List<Oficina>();

        public void OnGet()
        {
            // Carga las oficinas desde la base de datos al inicializar la vista
            ListaOficinas = _context.Oficina.ToList();
        }
    }
}