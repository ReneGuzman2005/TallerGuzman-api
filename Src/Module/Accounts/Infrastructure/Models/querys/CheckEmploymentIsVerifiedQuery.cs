namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.Querys
{
	public class CheckEmploymentIsVerifiedQuery
	{
		public static string CheckEmploymentIsVerified() =>
			@"
            SELECT 1

            FROM tg_employment

            WHERE id_tg_account = @id
              AND deleted_at IS NULL
              AND is_verified = TRUE

            LIMIT 1;
            ";
	}
}

