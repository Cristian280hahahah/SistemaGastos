using Microsoft.EntityFrameworkCore;
using SistemaGastos.Modelos; // Esto es para que encuentre tu clase Gasto

namespace SistemaGastos.Data
{
    // El Contexto es el encargado de hablar con la base de datos SQLite
    public class Contexto : DbContext
    {
        public Contexto(DbContextOptions<Contexto> options)
            : base(options)
        {
        }

        // Aquí definimos la tabla. El Lic. preguntará qué es esto:
        // "Es la representación de la tabla Gastos en mi código C#"
        public DbSet<Gasto> Gastos { get; set; } = default!;
    }
}
