namespace asiastencias_api.Src.Module.Employment.Infrastructure.Models.Querys
{
	public class ReadEmploymentQuery
	{
		public static string ReadEmployment() =>
			@"
			SELECT
				full_name AS fullName,
				email,
				phone_prefix,
				phone,
				is_verified AS isVerifi

			FROM
				tg_employment

			WHERE
				id_tg_account = @idAccount
				AND deleted_at IS NULL;
		";
	}
}
