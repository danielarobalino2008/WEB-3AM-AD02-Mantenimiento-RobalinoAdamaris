using AutoServiceXYZ.Models;
namespace AutoServiceXYZ.Repositories.Interfaces;
public interface ITipoMantenimientoRepository
{
    Task<IReadOnlyList<TipoMantenimiento>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
