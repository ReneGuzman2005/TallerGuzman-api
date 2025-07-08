using BCrypt.Net;


namespace asiastencias_api.Common.PasswordHashService
{
	public class PasswordHashService
	{
		// Hashea la contraseña antes de guardar en la base de datos
		public string HashPassword(string plainPassword)
		{
			return BCrypt.Net.BCrypt.HashPassword(plainPassword);
		}

		// Verifica la contraseña ingresada contra su hash almacenado
		public bool VerifyPassword(string plainPassword, string hashedPassword)
		{
			return BCrypt.Net.BCrypt.Verify(plainPassword, hashedPassword);
		}
	}
}
