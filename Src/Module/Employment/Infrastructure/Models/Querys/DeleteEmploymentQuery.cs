namespace asiastencias_api.Src.Module.Employment.Infrastructure.Models.Querys
{
	public class DeleteEmploymentQuery
	{
		public static string DeleteEmployment() =>
			@"
			UPDATE tg_employment

			SET deleted_at = CURRENT_TIMESTAMP

			WHERE id = @id;
			";
	}
}
