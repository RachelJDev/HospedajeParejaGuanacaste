using System.ComponentModel.DataAnnotations;

namespace HospedajeParejaGuanacaste.Models
{
    public class Habitacion
    {
        [Display(Name = "Número de habitación")]
        [Required(ErrorMessage = "El número de habitación es obligatorio.")]
        [Range(1, 500, ErrorMessage = "El número de habitación debe estar entre 1 y 500.")]
        public int NumeroHabitacion { get; set; }

        [Display(Name = "Tipo de habitación")]
        [Required(ErrorMessage = "Debe seleccionar el tipo de habitación.")]
        public string TipoHabitacion { get; set; } = string.Empty;

        [Display(Name = "Tarifa por noche")]
        [Required(ErrorMessage = "La tarifa por noche es obligatoria.")]
        [Range(50, 800, ErrorMessage = "La tarifa por noche debe estar entre 50 y 800 dólares.")]
        public decimal TarifaPorNoche { get; set; }

        [Display(Name = "Tv satelital")]
        [Required(ErrorMessage = "Debe indicar si tiene TV satelital.")]
        public bool TvSatelital { get; set; }

        [Display(Name = "Pendientes de mantenimiento")]
        [StringLength(500, ErrorMessage = "Los pendientes de mantenimiento no pueden superar los 500 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ0-9 .,;:()/-]*$", ErrorMessage = "Los pendientes de mantenimiento deben ser alfanuméricos.")]
        public string PendientesMantenimiento { get; set; } = string.Empty;
    }

}

