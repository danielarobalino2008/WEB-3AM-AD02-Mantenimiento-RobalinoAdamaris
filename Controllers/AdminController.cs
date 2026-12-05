using AutoServiceXYZ.Models;
using AutoServiceXYZ.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace AutoServiceXYZ.Controllers;

public sealed class AdminController(IMantenimientoService service, ILogger<AdminController> logger) : Controller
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
            logger.LogError(ex, "No se pudo cargar el panel de mantenimiento.");
            TempData["Error"] = "No se pudo conectar a SQL Server. Revisa la configuración y crea la base de datos.";
            return View(new MantenimientosIndexViewModel());
        }
    }
}
