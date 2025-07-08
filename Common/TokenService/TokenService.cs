using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;


namespace asiastencias_api.Common.TokenService
{
	public class TokenService
	{
		private readonly string secretKey;

		public TokenService(string key)
		{
			secretKey = key;
		}

		public string CreateAccessToken(string idAccount, string username, string idAppRole)
		{
			var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
			var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

			var claims = new[]
			{
				new Claim("idAccount", idAccount),
				new Claim("username", username),
				new Claim("role", idAppRole),
				new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
			};

			var token = new JwtSecurityToken(
				issuer: "TecnologyDev",
				audience: "MonitoreoAsistenciaApp",
				claims: claims,
				expires: DateTime.UtcNow.AddHours(1),
				signingCredentials: creds
			);

			return new JwtSecurityTokenHandler().WriteToken(token);
		}
	}
}

