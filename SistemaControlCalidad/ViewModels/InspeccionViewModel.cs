using SistemaControlCalidad.Helpers;
using SistemaControlCalidad.Models;

namespace SistemaControlCalidad.ViewModels
{
    public class InspeccionViewModel
    {
        public InspeccionCalidad Inspeccion { get; set; } = null!;

        public double PorcentajeDefectuoso => Inspeccion.PorcentajeDefectuoso;

        public string NivelCalidad => ReglasCalidad.DeterminarNivelCalidad(PorcentajeDefectuoso);

        public string ColorIndicador => ReglasCalidad.ColorNivel(NivelCalidad);

        public string EstadoDescriptivo =>
            Inspeccion.Resultado == "Aprobado"
                ? $"Lote conforme ({PorcentajeDefectuoso}% de defectos)"
                : $"Lote no conforme — supera tolerancia ({PorcentajeDefectuoso}% de defectos)";
    }
}
