namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys
{
	public class CreateAccountQuery
	{
		public static string CreateAccount() =>

			@"INSERT INTO tg_account
				(
					full_name,
					email,
					username,
					password_hash,
					phone_prefix,
					phone,
					id_app_role,
					id_app_gender
				)
				VALUES
				(
					@fullName,
					@email,
					@username,
					@password,
					@phonePrefix,
					@phone,
					@idAppRole,
					@idAppGender
				)
				
				RETURNING id;
			";
	}
}
