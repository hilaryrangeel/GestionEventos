using System.ComponentModel.DataAnnotations;

namespace GestionEventosUniversidad.ViewModels;

public class ProyectoFormViewModel
{
    public int ProyectoID { get; set; }

    [Required(ErrorMessage = "Escribe el nombre del proyecto.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    [Display(Name = "Nombre del proyecto")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe una descripción.")]
    [StringLength(2000, ErrorMessage = "Máximo 2000 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica tu carrera o departamento.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    [Display(Name = "Carrera o departamento")]
    public string CarreraDepartamento { get; set; } = string.Empty;

    // Solo para mostrar: el responsable sale de la sesión y la fecha la pone el servidor (nunca del formulario).
    public string? NombreEstudiante { get; set; }
    public DateTime? FechaPublicacion { get; set; }
}
