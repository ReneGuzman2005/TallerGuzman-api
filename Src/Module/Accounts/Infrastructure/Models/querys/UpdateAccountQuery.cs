namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys
{
	public class UpdateAccountQuery
	{
		public static string UpdateAccount() =>

			@"UPDATE tg_account
            SET

                full_name = @fullName,
                email = @email,
                username = @username,
                password_hash = @password,
                phone_prefix = @phonePrefix,
                phone = @phone,
                id_app_role = @idAppRole,
                id_app_gender = @idAppGender,
                updated_at = CURRENT_TIMESTAMP

            WHERE id = @id;

			";
	}
}
