namespace SistemaControlCalidad.Helpers
{
    public static class ReglasCalidad
    {
        public const double UmbralRechazo = 5.0; // 5% máximo permitido

        // Calcula el % de defectos
        public static double CalcularPorcentaje(int inspeccionadas, int defectuosas)
        {
            if (inspeccionadas <= 0) return 0;
            return Math.Round((double)defectuosas / inspeccionadas * 100, 2);
        }

        // Aplica la regla del 5%: si supera el umbral, el resultado se fuerza a "Rechazado"
        public static string DeterminarResultado(double porcentajeDefectos, string resultadoSolicitado)
        {
            if (porcentajeDefectos > UmbralRechazo)
                return "Rechazado";

            return resultadoSolicitado == "Rechazado" ? "Rechazado" : "Aprobado";
        }

        // Nivel de calidad según % de defectos
        public static string DeterminarNivelCalidad(double porcentaje)
        {
            if (porcentaje <= 1) return "Excelente";
            if (porcentaje <= 3) return "Bueno";
            if (porcentaje <= 5) return "Regular";
            return "Crítico";
        }

        public static string ColorNivel(string nivel) => nivel switch
        {
            "Excelente" => "success",
            "Bueno" => "info",
            "Regular" => "warning",
            _ => "danger"
        };
    }
}
