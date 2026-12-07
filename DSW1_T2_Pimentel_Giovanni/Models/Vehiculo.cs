using System.ComponentModel.DataAnnotations;

namespace DSW1_T2_Pimentel_Giovanni.Models
{
    public class Vehiculo
    {
        public const string Disponible = "Disponible";
        public const string Reservado = "Reservado";
        public const string Mantenimiento = "Mantenimiento";

        public static readonly string[] Estados = { Disponible, Reservado, Mantenimiento };

        public const int AnioMinimo = 1950;

        public int Id { get; set; }

        [Display(Name = "Placa")]
        [Required(ErrorMessage = "La placa es obligatoria.")]
        [StringLength(10, ErrorMessage = "Máximo 10 caracteres.")]
        public string Placa { get; set; } = string.Empty;

        [Display(Name = "Marca")]
        [Required(ErrorMessage = "La marca es obligatoria.")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
        public string Marca { get; set; } = string.Empty;

        [Display(Name = "Modelo")]
        [Required(ErrorMessage = "El modelo es obligatorio.")]
        [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
        public string Modelo { get; set; } = string.Empty;

        [Display(Name = "Año")]
        [Required(ErrorMessage = "El año es obligatorio.")]
        [AnioValido]
        public int? Anio { get; set; }

        [Display(Name = "Precio")]
        [Required(ErrorMessage = "El precio es obligatorio.")]
        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
        public decimal? Precio { get; set; }

        [Display(Name = "Estado")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        [RegularExpression("^(Disponible|Reservado|Mantenimiento)$",
            ErrorMessage = "El estado solo puede ser Disponible, Reservado o Mantenimiento.")]
        public string Estado { get; set; } = string.Empty;
    }

    public class AnioValidoAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not int anio)
            {
                return ValidationResult.Success;
            }

            int anioMaximo = DateTime.Today.Year + 1;
            if (anio < Vehiculo.AnioMinimo || anio > anioMaximo)
            {
                return new ValidationResult($"El año debe estar entre {Vehiculo.AnioMinimo} y {anioMaximo}.");
            }
            return ValidationResult.Success;
        }
    }
}
