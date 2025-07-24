using System.Globalization;
using System.Text.RegularExpressions;


namespace asiastencias_api.Common.Validators
{
	/// <summary>
	/// Valida que un entero sea mayor que cero.
	/// </summary>
	public class IdValidator : RangeAttribute
	{
		public IdValidator() : base(1, int.MaxValue)
		{
			ErrorMessage = "El valor debe ser mayor que 0.";
		}
	}

	/// <summary>
	/// Valida que una cadena tenga una longitud mínima y máxima.
	/// </summary>
	public class StringValidator : StringLengthAttribute
	{
		public StringValidator(int minimumLength, int maximumLength)
			: base(maximumLength)
		{
			MinimumLength = minimumLength;
			ErrorMessage = $"El texto debe tener entre {minimumLength} y {maximumLength} caracteres.";
		}
	}
	/// <summary>
	/// Valida que un número de teléfono tenga exactamente 8 dígitos.
	/// </summary>
	public class PhoneValidator : ValidationAttribute
	{
		public PhoneValidator()
		{
			ErrorMessage = "El número de teléfono debe tener 8 dígitos numéricos.";
		}

		public override bool IsValid(object value)
		{
			if (value == null) return true; // Lo maneja [Required]
			var phone = value.ToString();
			return Regex.IsMatch(phone, @"^\d{8}$");
		}
	}

	/// <summary>
	/// Valida que un valor decimal sea mayor que 0.
	/// </summary>
	public class DecimalValidator : ValidationAttribute
	{
		public DecimalValidator()
		{
			ErrorMessage = "El valor debe ser mayor que 0.";
		}

		public override bool IsValid(object value)
		{
			if (value == null) return true; // Se valida por separado con [Required]

			if (decimal.TryParse(value.ToString(), out var result))
			{
				return result > 0;
			}

			return false;
		}
	}
	public class DateValidatorAttribute : ValidationAttribute
	{
		private readonly string _dateFormat;

		public DateValidatorAttribute(string dateFormat)
		{
			_dateFormat = dateFormat;
		}

		protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
		{
			if (value == null)
			{
				// Si el valor es nulo, y la propiedad es opcional (nullable), se considera válido.
				// Si es requerido, se debe usar [Required] junto con este validador.
				return ValidationResult.Success;
			}

			// Intentar convertir el valor a string, luego a DateTime
			if (value is DateTime dateTime)
			{
				// Si ya es un DateTime, lo formateamos para compararlo con el formato deseado.
				// Esto es útil si el binding del modelo ya lo convirtió.
				string dateString = dateTime.ToString(_dateFormat, CultureInfo.InvariantCulture);
				if (DateTime.TryParseExact(dateString, _dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
				{
					return ValidationResult.Success;
				}
			}
			else if (value is string dateStringValue)
			{
				// Si el valor es una cadena, intentar parsearla con el formato exacto.
				if (DateTime.TryParseExact(dateStringValue, _dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
				{
					return ValidationResult.Success;
				}
			}

			return new ValidationResult($"El campo {validationContext.DisplayName} debe tener el formato de fecha '{_dateFormat}'.");
		}
	}
}
