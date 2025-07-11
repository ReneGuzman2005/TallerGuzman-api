namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.Querys
{
	public class CreateCreateAccessTokenQuery
	{
		public static string CreateToken() =>
			@"
            INSERT INTO tg_access_token
            (
                access_token,
                expires_at,
                id_tg_account
            )
            VALUES
            (
                @accessToken,
                @expiresAt,
                @idAccount
            )
            RETURNING access_token;
            ";
	}
}
