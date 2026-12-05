namespace AutoServiceXYZ.Models;

public sealed class Mantenimiento
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public string Placa { get; set; } = string.Empty;
    public int TipoMantenimientoId { get; set; }
    public string TipoServicio { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public TimeSpan Hora { get; set; }
    public int Kilometraje { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public string? Observaciones { get; set; }
}
