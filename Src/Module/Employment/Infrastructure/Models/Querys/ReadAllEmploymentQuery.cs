namespace asiastencias_api.Src.Module.Employment.Infrastructure.Models.Querys
{
	public class ReadAllEmploymentQuery
	{
		public static string ReadAllEmployment() =>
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
			WHERE deleted_at IS NULL
			AND is_verified = false;
		";
	}
}
