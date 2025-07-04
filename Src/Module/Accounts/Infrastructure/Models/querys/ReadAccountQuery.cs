namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys
{
	public class ReadAccountQuery
	{
		public static string ReadAccount =>
			@"SELECT

				id,
				full_name,
				email,
				username,
				password_hash,
				is_active,
				phone_prefix,
				phone,
				created_at,
				id_app_role,
				id_app_gender

			FROM tg_account
	
			WHERE deleted_at = IS NULL

			ORDER BY id ASC;
			";
	}
}
