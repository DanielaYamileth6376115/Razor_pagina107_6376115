namespace Razor_Pag107.Pages.Models
{
    public class Oficina
    {
        public int id { get; set; }
        public string? ubicacion { get; set; } 
        public int cantidadMaximaEmpleados { get; set; }

        public bool atendeClientes { get; set; }
    }
}
