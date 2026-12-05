using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AutoServiceXYZ.Models;

public sealed class MantenimientoFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Selecciona un vehículo.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un vehículo válido.")]
    [Display(Name = "Vehículo")]
    public int VehiculoId { get; set; }

    [Required(ErrorMessage = "Selecciona un tipo de servicio.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un servicio válido.")]
    [Display(Name = "Tipo de mantenimiento")]
    public int TipoMantenimientoId { get; set; }

    [Required(ErrorMessage = "Ingresa la fecha.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateTime? Fecha { get; set; }

    [Required(ErrorMessage = "Ingresa la hora.")]
    [DataType(DataType.Time)]
    [Range(typeof(TimeSpan), "00:00:00", "23:59:59", ErrorMessage = "La hora debe estar entre 00:00 y 23:59.")]
    [Display(Name = "Hora")]
    public TimeSpan? Hora { get; set; }

    [Required(ErrorMessage = "Ingresa el kilometraje.")]
    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje no puede ser negativo.")]
    [Display(Name = "Kilometraje (km)")]
    public int? Kilometraje { get; set; }

    [Required(ErrorMessage = "Ingresa las observaciones.")]
    [StringLength(500, ErrorMessage = "Las observaciones admiten hasta 500 caracteres.")]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    public IEnumerable<SelectListItem> Vehiculos { get; set; } = Array.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> TiposMantenimiento { get; set; } = Array.Empty<SelectListItem>();
}
