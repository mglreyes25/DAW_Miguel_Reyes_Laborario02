using SistemaControlCalidad.Models;

namespace SistemaControlCalidad.ViewModels
{
    public class DashboardCalidadViewModel
    {
        public int TotalInspecciones { get; set; }
        public int TotalAprobadas { get; set; }
        public int TotalRechazadas { get; set; }
        public double PromedioDefectos { get; set; }
        public string InspectorLider { get; set; } = "N/A";
        public string ProductoConMasDefectos { get; set; } = "N/A";
        public List<InspeccionCalidad> UltimasCinco { get; set; } = new();
        public DateTime FechaServidor { get; set; } = DateTime.Now;

        public double TasaAprobacion =>
            TotalInspecciones == 0 ? 0 : Math.Round((double)TotalAprobadas / TotalInspecciones * 100, 2);
    }
}
