using SistemaControlCalidad.Models;

namespace SistemaControlCalidad.Repositories
{
    public interface ICalidadRepository
    {
        List<InspeccionCalidad> ObtenerTodas();
        InspeccionCalidad? ObtenerPorId(int id);
        List<InspeccionCalidad> ObtenerAprobadas();
        List<InspeccionCalidad> ObtenerRechazadas();
        List<InspeccionCalidad> Buscar(string texto);
        List<InspeccionCalidad> Filtrar(string? producto, string? inspector, string? resultado);
        bool ExisteNumeroInspeccion(string numero, int idExcluir = 0);
        void Agregar(InspeccionCalidad inspeccion);
        bool Actualizar(InspeccionCalidad inspeccion);
        (bool exito, string mensaje) Eliminar(int id);
        List<string> ObtenerInspectores();
        List<string> ObtenerProductos();
        List<string> ObtenerTiposDefecto();
    }
}
