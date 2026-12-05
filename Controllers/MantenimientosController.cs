using AutoServiceXYZ.Models;
using AutoServiceXYZ.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace AutoServiceXYZ.Controllers;

public sealed class MantenimientosController(IMantenimientoService service, ILogger<MantenimientosController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        try
        {
            return View(new MantenimientosIndexViewModel { Mantenimientos = await service.ListarAsync(cancellationToken) });
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "No se pudo consultar SQL Server.");
            TempData["Error"] = "No se pudo conectar a SQL Server. Revisa appsettings.json y ejecuta Scripts/BaseDatos.sql.";
            return View(new MantenimientosIndexViewModel());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new MantenimientoFormViewModel { Fecha = DateTime.Today, Hora = DateTime.Now.TimeOfDay };
        await CargarCatalogosAsync(model, cancellationToken);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MantenimientoFormViewModel model, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.CrearAsync(model, cancellationToken);
                TempData["Success"] = "La solicitud de mantenimiento fue registrada.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Error al registrar el mantenimiento.");
                ModelState.AddModelError(string.Empty, "No se pudo guardar en SQL Server. Confirma que la base de datos esté creada y accesible.");
            }
        }
        await CargarCatalogosAsync(model, cancellationToken);
        return View("Form", model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        try
        {
            var item = await service.ObtenerAsync(id, cancellationToken);
            if (item is null) return NotFound();
            var model = new MantenimientoFormViewModel
            {
                Id = item.Id, VehiculoId = item.VehiculoId, TipoMantenimientoId = item.TipoMantenimientoId,
                Fecha = item.Fecha, Hora = item.Hora, Kilometraje = item.Kilometraje, Observaciones = item.Observaciones
            };
            await CargarCatalogosAsync(model, cancellationToken);
            return View("Form", model);
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Error al consultar el mantenimiento {Id}.", id);
            TempData["Error"] = "No se pudo consultar el registro en SQL Server.";
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MantenimientoFormViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id) return BadRequest();
        if (ModelState.IsValid)
        {
            try
            {
                if (!await service.ActualizarAsync(model, cancellationToken)) return NotFound();
                TempData["Success"] = "Los cambios fueron guardados.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex) { ModelState.AddModelError(string.Empty, ex.Message); }
            catch (SqlException ex)
            {
                logger.LogError(ex, "Error al editar el mantenimiento {Id}.", id);
                ModelState.AddModelError(string.Empty, "No se pudo actualizar en SQL Server. Revisa la conexión y las relaciones del registro.");
            }
        }
        await CargarCatalogosAsync(model, cancellationToken);
        return View("Form", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeState(int id, string estado, CancellationToken cancellationToken)
    {
        try
        {
            if (!await service.CambiarEstadoAsync(id, estado, cancellationToken)) TempData["Error"] = "No se encontró la solicitud.";
            else TempData["Success"] = "El estado fue actualizado.";
        }
        catch (ArgumentException ex) { TempData["Error"] = ex.Message; }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Error al cambiar estado del mantenimiento {Id}.", id);
            TempData["Error"] = "No se pudo actualizar el estado en SQL Server.";
        }
        return RedirectToAction("Index", "Admin");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            if (!await service.EliminarAsync(id, cancellationToken)) TempData["Error"] = "No se encontró la solicitud.";
            else TempData["Success"] = "La solicitud fue eliminada.";
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Error al eliminar el mantenimiento {Id}.", id);
            TempData["Error"] = "No se pudo eliminar la solicitud en SQL Server.";
        }
        return RedirectToAction("Index", "Admin");
    }

    private async Task CargarCatalogosAsync(MantenimientoFormViewModel model, CancellationToken cancellationToken)
    {
        var vehiculos = await service.ListarVehiculosAsync(cancellationToken);
        var tipos = await service.ListarTiposAsync(cancellationToken);
        model.Vehiculos = vehiculos.Select(x => new SelectListItem($"{x.Placa} — {x.Marca} {x.Modelo} ({x.Anio})", x.Id.ToString()));
        model.TiposMantenimiento = tipos.Select(x => new SelectListItem(x.Nombre, x.Id.ToString()));
    }
}
