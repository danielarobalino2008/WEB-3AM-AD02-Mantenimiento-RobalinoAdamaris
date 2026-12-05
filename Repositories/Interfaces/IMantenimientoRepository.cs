using AutoServiceXYZ.Models;

namespace AutoServiceXYZ.Repositories.Interfaces;

public interface IMantenimientoRepository
{
    Task<IReadOnlyList<Mantenimiento>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Mantenimiento?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(Mantenimiento item, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Mantenimiento item, CancellationToken cancellationToken = default);
    Task<bool> ChangeStateAsync(int id, string state, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
