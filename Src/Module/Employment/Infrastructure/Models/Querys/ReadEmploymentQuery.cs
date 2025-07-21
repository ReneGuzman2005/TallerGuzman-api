namespace asiastencias_api.Src.Module.Employment.Infrastructure.Models.Querys
{
	public class ReadEmploymentQuery
	{
		public static string ReadEmployment() =>
			@"
			SELECT
				id,
				full_name AS fullName,
				email,
				phone_prefix AS phonePrefix,
				phone,
				is_verified AS isVerified
			FROM
				tg_employment
			WHERE
				id_tg_account = @idAccount
				AND deleted_at IS NULL;
		";
	}
}
