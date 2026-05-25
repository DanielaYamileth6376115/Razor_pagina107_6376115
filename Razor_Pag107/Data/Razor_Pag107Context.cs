using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Razor_Pag107.Pages.Models;

namespace Razor_Pag107.Data
{
    public class Razor_Pag107Context : DbContext
    {
        public Razor_Pag107Context (DbContextOptions<Razor_Pag107Context> options)
            : base(options)
        {
        }

        public DbSet<Razor_Pag107.Pages.Models.Empleado> Empleado { get; set; } = default!;
        public DbSet<Razor_Pag107.Pages.Models.Cliente> Cliente { get; set; } = default!;
        public DbSet<Razor_Pag107.Pages.Models.Oficina> Oficina { get; set; } = default!;
        public DbSet<Razor_Pag107.Pages.Models.EmpleadosContables> EmpleadosContables { get; set; } = default!;
        public DbSet<Razor_Pag107.Pages.Models.EmpleadoDeveloper> EmpleadoDeveloper { get; set; } = default!;
    }
}
