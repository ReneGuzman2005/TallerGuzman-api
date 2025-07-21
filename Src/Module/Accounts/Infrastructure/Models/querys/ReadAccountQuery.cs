namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.Querys
{
	public class ReadAccountQuery
	{
		public static string ReadAccount() =>
			@"
            SELECT
                id,
                full_name AS ""fullName"",
                email,
                username,
                password_hash AS ""passwordHash"",
                is_active AS ""isActive"",
                phone_prefix AS ""phonePrefix"",
                phone,
                created_at AS ""createdAt"",
                id_app_role AS ""idAppRole"",
                id_app_gender AS ""idAppGender""
            FROM tg_account
            WHERE deleted_at IS NULL
            ORDER BY id ASC;
			";
	}
}
