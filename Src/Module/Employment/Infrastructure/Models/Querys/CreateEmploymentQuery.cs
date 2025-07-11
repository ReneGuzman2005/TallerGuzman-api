namespace asiastencias_api.Src.Module.Employment.Infrastructure.Models.Querys
{
	public class CreateEmploymentQuery
	{
		public static string CreateEmployment() =>
			@"
                INSERT INTO tg_employment (
                    full_name, email, phone_prefix, phone, id_tg_account
                )
                SELECT 
                    full_name, email, phone_prefix, phone, id
                FROM tg_account
                WHERE id = @idAccount
                RETURNING id;
             ";
	}
}
