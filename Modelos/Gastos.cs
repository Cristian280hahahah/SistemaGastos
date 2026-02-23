using System.ComponentModel.DataAnnotations; // Para validaciones de datos

namespace SistemaGastos.Modelos
{
    // Clase que representa la tabla de Gastos en la base de datos
    public class Gasto
    {
        // El ID es la llave primaria. Se incrementa solo (1, 2, 3...)
        public int Id { get; set; }

        [Required(ErrorMessage = "La descripción del gasto es obligatoria")]
        [StringLength(100, ErrorMessage = "No uses más de 100 caracteres")]
        [Display(Name = "Concepto de Gasto")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Range(0.01, 999999, ErrorMessage = "El monto debe ser mayor a cero")]
        [Display(Name = "Monto del Gasto")]
        public decimal Monto { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        // --- SISTEMA DE CATEGORÍAS ---
        // Aquí es donde el Lic. verá lo que pediste: comida, servicios, transporte.

        [Required(ErrorMessage = "Selecciona una categoría")]
        [Display(Name = "Categoría")]
        public string TipoCategoria { get; set; } = string.Empty;
        // Nota: Aquí el usuario escribirá o elegirá: "Comida", "Luz", "Agua", "Transporte"
    }
}