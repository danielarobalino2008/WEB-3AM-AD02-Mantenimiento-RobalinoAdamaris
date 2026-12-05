using AutoServiceXYZ.Models;
namespace AutoServiceXYZ.Repositories.Interfaces;
public interface IVehiculoRepository
{
    Task<IReadOnlyList<Vehiculo>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}
