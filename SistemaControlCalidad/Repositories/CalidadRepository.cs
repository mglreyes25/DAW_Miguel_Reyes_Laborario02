using SistemaControlCalidad.Helpers;
using SistemaControlCalidad.Models;

namespace SistemaControlCalidad.Repositories
{
    public class CalidadRepository : ICalidadRepository
    {
        private readonly List<InspeccionCalidad> _inspecciones;
        private int _nextId;

        private readonly string[] _productos = { "Motor A1", "Chasis B2", "Panel C3", "Sensor D4", "Cableado E5" };
        private readonly string[] _inspectores = { "Ana Torres", "Luis Medina", "Carla Ríos", "Jorge Paredes", "Sofía Reyes" };
        private readonly string[] _tiposDefecto = { "Rayón", "Ensamble incorrecto", "Falla eléctrica", "Dimensión fuera de rango", "Ninguno" };

        public CalidadRepository()
        {
            _inspecciones = new List<InspeccionCalidad>();
            SeedData();
        }

        private void SeedData()
        {
            var rnd = new Random(42); // semilla fija para datos reproducibles
            for (int i = 1; i <= 35; i++)
            {
                int inspeccionadas = rnd.Next(50, 300);
                // La mayoría de lotes con pocos defectos, algunos críticos
                double probabilidadDefecto = rnd.NextDouble() < 0.2 ? 0.10 : 0.02;
                int defectuosas = (int)Math.Round(inspeccionadas * probabilidadDefecto * rnd.NextDouble() * 2);
                defectuosas = Math.Min(defectuosas, inspeccionadas);

                double porcentaje = ReglasCalidad.CalcularPorcentaje(inspeccionadas, defectuosas);
                string resultado = ReglasCalidad.DeterminarResultado(porcentaje, "Aprobado");

                _inspecciones.Add(new InspeccionCalidad
                {
                    Id = i,
                    NumeroInspeccion = $"INS-{1000 + i}",
                    Lote = $"LOTE-{200 + i}",
                    Producto = _productos[rnd.Next(_productos.Length)],
                    Inspector = _inspectores[rnd.Next(_inspectores.Length)],
                    CantidadInspeccionada = inspeccionadas,
                    CantidadDefectuosa = defectuosas,
                    TipoDefecto = defectuosas == 0 ? "Ninguno" : _tiposDefecto[rnd.Next(_tiposDefecto.Length)],
                    Resultado = resultado,
                    FechaInspeccion = DateTime.Now.AddDays(-rnd.Next(1, 60))
                });
            }
            _nextId = 36;
        }

        public List<InspeccionCalidad> ObtenerTodas() =>
            _inspecciones.OrderByDescending(x => x.FechaInspeccion).ToList();

        public InspeccionCalidad? ObtenerPorId(int id) =>
            _inspecciones.FirstOrDefault(x => x.Id == id);

        public List<InspeccionCalidad> ObtenerAprobadas() =>
            _inspecciones.Where(x => x.Resultado == "Aprobado").ToList();

        public List<InspeccionCalidad> ObtenerRechazadas() =>
            _inspecciones.Where(x => x.Resultado == "Rechazado").ToList();

        public List<InspeccionCalidad> Buscar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return ObtenerTodas();
            texto = texto.ToLower();
            return _inspecciones.Where(x =>
                x.NumeroInspeccion.ToLower().Contains(texto) ||
                x.Lote.ToLower().Contains(texto) ||
                x.Producto.ToLower().Contains(texto) ||
                x.Inspector.ToLower().Contains(texto)
            ).OrderByDescending(x => x.FechaInspeccion).ToList();
        }

        public List<InspeccionCalidad> Filtrar(string? producto, string? inspector, string? resultado)
        {
            var query = _inspecciones.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(producto))
                query = query.Where(x => x.Producto == producto);

            if (!string.IsNullOrWhiteSpace(inspector))
                query = query.Where(x => x.Inspector == inspector);

            if (!string.IsNullOrWhiteSpace(resultado))
                query = query.Where(x => x.Resultado == resultado);

            return query.OrderByDescending(x => x.FechaInspeccion).ToList();
        }

        public bool ExisteNumeroInspeccion(string numero, int idExcluir = 0) =>
            _inspecciones.Any(x => x.NumeroInspeccion.Equals(numero, StringComparison.OrdinalIgnoreCase) && x.Id != idExcluir);

        public void Agregar(InspeccionCalidad inspeccion)
        {
            inspeccion.Id = _nextId++;
            double porcentaje = ReglasCalidad.CalcularPorcentaje(inspeccion.CantidadInspeccionada, inspeccion.CantidadDefectuosa);
            inspeccion.Resultado = ReglasCalidad.DeterminarResultado(porcentaje, inspeccion.Resultado);
            _inspecciones.Add(inspeccion);
        }

        public bool Actualizar(InspeccionCalidad inspeccion)
        {
            var existente = ObtenerPorId(inspeccion.Id);
            if (existente == null) return false;

            double porcentaje = ReglasCalidad.CalcularPorcentaje(inspeccion.CantidadInspeccionada, inspeccion.CantidadDefectuosa);

            existente.NumeroInspeccion = inspeccion.NumeroInspeccion;
            existente.Lote = inspeccion.Lote;
            existente.Producto = inspeccion.Producto;
            existente.Inspector = inspeccion.Inspector;
            existente.CantidadInspeccionada = inspeccion.CantidadInspeccionada;
            existente.CantidadDefectuosa = inspeccion.CantidadDefectuosa;
            existente.TipoDefecto = inspeccion.TipoDefecto;
            existente.Resultado = ReglasCalidad.DeterminarResultado(porcentaje, inspeccion.Resultado);
            existente.FechaInspeccion = inspeccion.FechaInspeccion;

            return true;
        }

        public (bool exito, string mensaje) Eliminar(int id)
        {
            var inspeccion = ObtenerPorId(id);
            if (inspeccion == null) return (false, "Registro no encontrado.");

            if (inspeccion.Resultado == "Aprobado")
                return (false, "No se puede eliminar una inspección con resultado 'Aprobado'.");

            _inspecciones.Remove(inspeccion);
            return (true, "Inspección eliminada correctamente.");
        }

        public List<string> ObtenerInspectores() => _inspectores.ToList();
        public List<string> ObtenerProductos() => _productos.ToList();
        public List<string> ObtenerTiposDefecto() => _tiposDefecto.ToList();
    }
}
