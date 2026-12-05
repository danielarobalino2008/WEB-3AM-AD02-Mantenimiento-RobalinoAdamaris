using AutoServiceXYZ.Models;
using AutoServiceXYZ.Repositories.Interfaces;
using AutoServiceXYZ.Services.Interfaces;

namespace AutoServiceXYZ.Services;

public sealed class MantenimientoService(
    IMantenimientoRepository mantenimientos,
    IVehiculoRepository vehiculos,
    ITipoMantenimientoRepository tipos) : IMantenimientoService
{
    private static readonly HashSet<string> EstadosPermitidos = new(StringComparer.Ordinal)
    {
        "Pendiente", "En revisión", "En proceso", "Cancelado", "Finalizado"
    };

    public Task<IReadOnlyList<Mantenimiento>> ListarAsync(CancellationToken cancellationToken = default) =>
        mantenimientos.GetAllAsync(cancellationToken);

    public Task<Mantenimiento?> ObtenerAsync(int id, CancellationToken cancellationToken = default) =>
        mantenimientos.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<Vehiculo>> ListarVehiculosAsync(CancellationToken cancellationToken = default) =>
        vehiculos.GetAllAsync(cancellationToken);

    public Task<IReadOnlyList<TipoMantenimiento>> ListarTiposAsync(CancellationToken cancellationToken = default) =>
        tipos.GetAllAsync(cancellationToken);

    public async Task<bool> CatalogosValidosAsync(int vehiculoId, int tipoId, CancellationToken cancellationToken = default) =>
        await vehiculos.ExistsAsync(vehiculoId, cancellationToken) &&
        await tipos.ExistsAsync(tipoId, cancellationToken);

    public async Task<int> CrearAsync(MantenimientoFormViewModel form, CancellationToken cancellationToken = default)
    {
        if (!await CatalogosValidosAsync(form.VehiculoId, form.TipoMantenimientoId, cancellationToken))
            throw new ArgumentException("El vehículo o el tipo de mantenimiento seleccionado ya no está disponible.");

        return await mantenimientos.CreateAsync(Map(form), cancellationToken);
    }

    public async Task<bool> ActualizarAsync(MantenimientoFormViewModel form, CancellationToken cancellationToken = default)
    {
        if (!await CatalogosValidosAsync(form.VehiculoId, form.TipoMantenimientoId, cancellationToken))
            throw new ArgumentException("El vehículo o el tipo de mantenimiento seleccionado ya no está disponible.");

        return await mantenimientos.UpdateAsync(Map(form), cancellationToken);
    }

    public Task<bool> CambiarEstadoAsync(int id, string estado, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        if (!EstadosPermitidos.Contains(estado)) throw new ArgumentException("El estado seleccionado no es válido.");
        return mantenimientos.ChangeStateAsync(id, estado, cancellationToken);
    }

    public Task<bool> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        return mantenimientos.DeleteAsync(id, cancellationToken);
    }

    private static Mantenimiento Map(MantenimientoFormViewModel form) => new()
    {
        Id = form.Id,
        VehiculoId = form.VehiculoId,
        TipoMantenimientoId = form.TipoMantenimientoId,
        Fecha = form.Fecha!.Value.Date,
        Hora = form.Hora!.Value,
        Kilometraje = form.Kilometraje!.Value,
        Observaciones = string.IsNullOrWhiteSpace(form.Observaciones) ? null : form.Observaciones.Trim()
    };
}

