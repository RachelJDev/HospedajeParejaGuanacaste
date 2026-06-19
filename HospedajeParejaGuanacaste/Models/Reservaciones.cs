using System.ComponentModel.DataAnnotations;

namespace HospedajeParejaGuanacaste.Models
{
    public class Reservaciones
    {
        [Display(Name = "Código de reservación")]
        [Required(ErrorMessage = "El código de reservación es obligatorio.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ0-9 ]{1,20}$", ErrorMessage = "El código debe ser alfanumérico y tener entre 1 y 20 caracteres.")]
        public string CodigoReservacion { get; set; } = string.Empty;

        [Display(Name = "Cliente")]
        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        public string IdentificacionCliente { get; set; } = string.Empty;

        [Display(Name = "Habitación")]
        [Required(ErrorMessage = "Debe seleccionar una habitación.")]
        [Range(1, 500, ErrorMessage = "Debe seleccionar una habitación válida.")]
        public int NumeroHabitacion { get; set; }

        [Display(Name = "Fecha de ingreso")]
        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaIngreso { get; set; }

        [Display(Name = "Fecha de salida")]
        [Required(ErrorMessage = "La fecha de salida es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaSalida { get; set; }

        [Display(Name = "Cantidad de personas")]
        [Required(ErrorMessage = "La cantidad de personas es obligatoria.")]
        [Range(1, 10, ErrorMessage = "La cantidad de personas debe estar entre 1 y 10.")]
        public int CantidadPersonas { get; set; }

        [Display(Name = "Estado de la reservación")]
        [Required(ErrorMessage = "Debe seleccionar el estado de la reservación.")]
        public string EstadoReservacion { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FechaSalida <= FechaIngreso)
            {
                yield return new ValidationResult(
                    "La fecha de salida debe ser posterior a la fecha de ingreso.",
                    new[] { nameof(FechaSalida) }
                );
            }
        }
    }
}

