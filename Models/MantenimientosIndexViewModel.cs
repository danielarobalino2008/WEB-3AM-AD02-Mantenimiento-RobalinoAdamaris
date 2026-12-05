using AutoServiceXYZ.Models;

namespace AutoServiceXYZ.Models;

public sealed class MantenimientosIndexViewModel
{
    public IReadOnlyList<Mantenimiento> Mantenimientos { get; init; } = Array.Empty<Mantenimiento>();
    public int Total => Mantenimientos.Count;
    public int Pendientes => Mantenimientos.Count(x => x.Estado == "Pendiente");
    public int Finalizados => Mantenimientos.Count(x => x.Estado == "Finalizado");
}
