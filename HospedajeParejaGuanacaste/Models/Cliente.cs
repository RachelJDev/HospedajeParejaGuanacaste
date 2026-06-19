
using System.ComponentModel.DataAnnotations;

namespace HospedajeParejaGuanacaste.Models
{

    public class Cliente : IValidatableObject
    {

        [Display(Name = "Tipo de identificación")]
        [Required(ErrorMessage = "Debe seleccionar el tipo de identificación.")]
        public string TipoIdentificacion { get; set; } = string.Empty;

        [Display(Name = "Identificación")]
        [Required(ErrorMessage = "La identificación es obligatoria.")]
        public string Identificacion { get; set; } = string.Empty;


        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ0-9 ]+$", ErrorMessage = "El nombre debe ser alfanumérico.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Primer apellido")]
        [Required(ErrorMessage = "El primer apellido es obligatorio.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ0-9 ]+$", ErrorMessage = "El primer apellido debe ser alfanumérico.")]
        [StringLength(75, MinimumLength = 3, ErrorMessage = "El primer apellido debe tener entre 3 y 75 caracteres.")]
        public string PrimerApellido { get; set; } = string.Empty;

        [Display(Name = "Segundo apellido")]
        [Required(ErrorMessage = "El segundo apellido es obligatorio.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ0-9 ]+$", ErrorMessage = "El segundo apellido debe ser alfanumérico.")]
        [StringLength(75, MinimumLength = 3, ErrorMessage = "El segundo apellido debe tener entre 3 y 75 caracteres.")]
        public string SegundoApellido { get; set; } = string.Empty;

        [Display(Name = "Fecha de nacimiento")]
        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime FechaNacimiento { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (TipoIdentificacion == "Cedula")
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(Identificacion, @"^\d-\d{4}-\d{4}$"))
                {
                    yield return new ValidationResult(
                        "La cédula debe tener el formato 1-1111-0909.",
                        new[] { nameof(Identificacion) }
                    );
                }
            }
            else if (TipoIdentificacion == "DIMEX")
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(Identificacion, @"^\d{12}$"))
                {
                    yield return new ValidationResult(
                        "El DIMEX debe contener 12 dígitos numéricos.",
                        new[] { nameof(Identificacion) }
                    );
                }
            }
            else if (TipoIdentificacion == "Pasaporte")
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(Identificacion, @"^[a-zA-Z0-9]{1,50}$"))
                {
                    yield return new ValidationResult(
                        "El pasaporte debe ser alfanumérico y tener entre 1 y 50 caracteres.",
                        new[] { nameof(Identificacion) }
                    );
                }
            }
            else
            {
                yield return new ValidationResult(
                    "Debe seleccionar un tipo de identificación válido.",
                    new[] { nameof(TipoIdentificacion) }
                );
            }
        }
    }



}
