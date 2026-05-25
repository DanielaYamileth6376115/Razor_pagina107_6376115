using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Razor_Pag107.Data;
using Razor_Pag107.Pages.Models;

namespace Razor_Pag107.Pages.Shared
{
    public class ClienteModel : PageModel
    {
        private readonly Razor_Pag107Context _context;

        public ClienteModel(Razor_Pag107Context context)
        {
            _context = context;
        }

        // Esta es la lista que leerá tu archivo HTML
        public List<Cliente> ListaClientes { get; set; } = new List<Cliente>();

        public void OnGet()
        {
            // Traemos los datos desde el DbSet 'Cliente' de tu contexto
            ListaClientes = _context.Cliente.ToList();
        }
    }
}