using System.ComponentModel.DataAnnotations;

namespace SistemaControlCalidad.Models
{
    public class InspeccionCalidad
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El número de inspección es obligatorio.")]
        [Display(Name = "N° Inspección")]
        public string NumeroInspeccion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El lote es obligatorio.")]
        [Display(Name = "Lote")]
        public string Lote { get; set; } = string.Empty;

        [Required(ErrorMessage = "El producto es obligatorio.")]
        [Display(Name = "Producto")]
        public string Producto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El inspector es obligatorio.")]
        [Display(Name = "Inspector")]
        public string Inspector { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor a 0.")]
        [Display(Name = "Cant. Inspeccionada")]
        public int CantidadInspeccionada { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "No puede ser negativa.")]
        [Display(Name = "Cant. Defectuosa")]
        public int CantidadDefectuosa { get; set; }

        [Display(Name = "Tipo de Defecto")]
        public string? TipoDefecto { get; set; }

        [Display(Name = "Resultado")]
        public string Resultado { get; set; } = "Aprobado"; // Aprobado / Rechazado

        [Display(Name = "Fecha de Inspección")]
        [DataType(DataType.Date)]
        public DateTime FechaInspeccion { get; set; } = DateTime.Now;

        // Propiedad calculada: % de unidades defectuosas
        public double PorcentajeDefectuoso =>
            CantidadInspeccionada == 0
                ? 0
                : Math.Round((double)CantidadDefectuosa / CantidadInspeccionada * 100, 2);
    }
}
