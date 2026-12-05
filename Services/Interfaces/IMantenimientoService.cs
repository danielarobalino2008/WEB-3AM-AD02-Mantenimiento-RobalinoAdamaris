using AutoServiceXYZ.Models;

namespace AutoServiceXYZ.Services.Interfaces;

public interface IMantenimientoService
{
    Task<IReadOnlyList<Mantenimiento>> ListarAsync(CancellationToken cancellationToken = default);
    Task<Mantenimiento?> ObtenerAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Vehiculo>> ListarVehiculosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TipoMantenimiento>> ListarTiposAsync(CancellationToken cancellationToken = default);
    Task<bool> CatalogosValidosAsync(int vehiculoId, int tipoId, CancellationToken cancellationToken = default);
    Task<int> CrearAsync(MantenimientoFormViewModel form, CancellationToken cancellationToken = default);
    Task<bool> ActualizarAsync(MantenimientoFormViewModel form, CancellationToken cancellationToken = default);
    Task<bool> CambiarEstadoAsync(int id, string estado, CancellationToken cancellationToken = default);
    Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default);
}
