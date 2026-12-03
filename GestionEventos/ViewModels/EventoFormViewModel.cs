using System.ComponentModel.DataAnnotations;

namespace GestionEventosUniversidad.ViewModels;

public class EventoFormViewModel
{
    public int EventoID { get; set; }

    [Required(ErrorMessage = "Escribe el nombre del evento.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    [Display(Name = "Nombre del evento")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe una descripción.")]
    [StringLength(2000, ErrorMessage = "Máximo 2000 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica la fecha y hora del evento.")]
    [DataType(DataType.DateTime)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-ddTHH:mm}", ApplyFormatInEditMode = true)]
    [Display(Name = "Fecha y hora")]
    public DateTime? FechaHora { get; set; }

    [Required(ErrorMessage = "Indica el lugar del evento.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    [Display(Name = "Lugar")]
    public string Lugar { get; set; } = string.Empty;

    [Required(ErrorMessage = "Indica quién organiza el evento.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    [Display(Name = "Organizador")]
    public string Organizador { get; set; } = string.Empty;

    [Required(ErrorMessage = "Elige una categoría.")]
    [StringLength(50)]
    [Display(Name = "Categoría")]
    public string Categoria { get; set; } = string.Empty;
}
