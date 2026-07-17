using Microsoft.AspNetCore.Mvc;
using SistemaControlCalidad.Models;
using SistemaControlCalidad.Repositories;
using SistemaControlCalidad.ViewModels;

namespace SistemaControlCalidad.Controllers
{
    public class CalidadController : Controller
    {
        private readonly ICalidadRepository _repo;

        public CalidadController(ICalidadRepository repo)
        {
            _repo = repo;
        }

        private void CargarListasApoyo()
        {
            ViewBag.Inspectores = _repo.ObtenerInspectores();
            ViewBag.Productos = _repo.ObtenerProductos();
            ViewBag.TiposDefecto = _repo.ObtenerTiposDefecto();
            ViewBag.Resultados = new List<string> { "Aprobado", "Rechazado" };
        }

        // GET: Calidad
        public IActionResult Index()
        {
            var lista = _repo.ObtenerTodas()
                .Select(i => new InspeccionViewModel { Inspeccion = i })
                .ToList();

            CargarListasApoyo();
            return View(lista);
        }

        // GET: Calidad/Dashboard
        public IActionResult Dashboard()
        {
            var todas = _repo.ObtenerTodas();
            var aprobadas = _repo.ObtenerAprobadas();
            var rechazadas = _repo.ObtenerRechazadas();

            var vm = new DashboardCalidadViewModel
            {
                TotalInspecciones = todas.Count,
                TotalAprobadas = aprobadas.Count,
                TotalRechazadas = rechazadas.Count,
                PromedioDefectos = todas.Count == 0 ? 0 : Math.Round(todas.Average(x => x.PorcentajeDefectuoso), 2),
                InspectorLider = todas
                    .GroupBy(x => x.Inspector)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault() ?? "N/A",
                ProductoConMasDefectos = todas
                    .GroupBy(x => x.Producto)
                    .OrderByDescending(g => g.Average(x => x.PorcentajeDefectuoso))
                    .Select(g => g.Key)
                    .FirstOrDefault() ?? "N/A",
                UltimasCinco = todas.Take(5).ToList(),
                FechaServidor = DateTime.Now
            };

            ViewData["Aprobadas"] = vm.TotalAprobadas;
            ViewData["Rechazadas"] = vm.TotalRechazadas;
            ViewData["TotalInspecciones"] = vm.TotalInspecciones;
            ViewData["PromedioDefectos"] = vm.PromedioDefectos;
            ViewData["FechaServidor"] = vm.FechaServidor;

            return View(vm);
        }

        // GET: Calidad/Detail/5
        public IActionResult Detail(int id)
        {
            var inspeccion = _repo.ObtenerPorId(id);
            if (inspeccion == null) return NotFound();

            var vm = new InspeccionViewModel { Inspeccion = inspeccion };
            return View(vm);
        }

        // GET: Calidad/Create
        public IActionResult Create()
        {
            CargarListasApoyo();
            return View(new InspeccionCalidad { FechaInspeccion = DateTime.Now });
        }

        // POST: Calidad/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InspeccionCalidad inspeccion)
        {
            if (inspeccion.CantidadDefectuosa > inspeccion.CantidadInspeccionada)
                ModelState.AddModelError("CantidadDefectuosa", "La cantidad defectuosa no puede superar la cantidad inspeccionada.");

            if (_repo.ExisteNumeroInspeccion(inspeccion.NumeroInspeccion))
                ModelState.AddModelError("NumeroInspeccion", "Ese número de inspección ya existe.");

            if (!ModelState.IsValid)
            {
                CargarListasApoyo();
                return View(inspeccion);
            }

            _repo.Agregar(inspeccion);
            TempData["Mensaje"] = "Inspección registrada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Calidad/Edit/5
        public IActionResult Edit(int id)
        {
            var inspeccion = _repo.ObtenerPorId(id);
            if (inspeccion == null) return NotFound();

            CargarListasApoyo();
            return View(inspeccion);
        }

        // POST: Calidad/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, InspeccionCalidad inspeccion)
        {
            if (id != inspeccion.Id) return BadRequest();

            if (inspeccion.CantidadDefectuosa > inspeccion.CantidadInspeccionada)
                ModelState.AddModelError("CantidadDefectuosa", "La cantidad defectuosa no puede superar la cantidad inspeccionada.");

            if (_repo.ExisteNumeroInspeccion(inspeccion.NumeroInspeccion, id))
                ModelState.AddModelError("NumeroInspeccion", "Ese número de inspección ya existe.");

            if (!ModelState.IsValid)
            {
                CargarListasApoyo();
                return View(inspeccion);
            }

            _repo.Actualizar(inspeccion);
            TempData["Mensaje"] = "Inspección actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Calidad/Delete/5
        public IActionResult Delete(int id)
        {
            var inspeccion = _repo.ObtenerPorId(id);
            if (inspeccion == null) return NotFound();

            return View(inspeccion);
        }

        // POST: Calidad/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var (exito, mensaje) = _repo.Eliminar(id);
            TempData["Mensaje"] = mensaje;
            TempData["Error"] = !exito;
            return RedirectToAction(nameof(Index));
        }

        // GET: Calidad/Buscar?texto=...
        public IActionResult Buscar(string texto)
        {
            var lista = _repo.Buscar(texto)
                .Select(i => new InspeccionViewModel { Inspeccion = i })
                .ToList();

            CargarListasApoyo();
            ViewBag.TextoBusqueda = texto;
            return View("Index", lista);
        }

        // GET: Calidad/Filtrar
        public IActionResult Filtrar(string? producto, string? inspector, string? resultado)
        {
            var lista = _repo.Filtrar(producto, inspector, resultado)
                .Select(i => new InspeccionViewModel { Inspeccion = i })
                .ToList();

            CargarListasApoyo();
            ViewBag.FiltroProducto = producto;
            ViewBag.FiltroInspector = inspector;
            ViewBag.FiltroResultado = resultado;
            return View("Index", lista);
        }
    }
}
