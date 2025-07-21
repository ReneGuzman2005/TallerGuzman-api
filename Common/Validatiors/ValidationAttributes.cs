using System.ComponentModel.DataAnnotations;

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
}
