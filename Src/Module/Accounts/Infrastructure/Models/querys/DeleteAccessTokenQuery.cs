namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.Querys
{
	public class DeleteAccessTokenQuery
	{
		public static string DeleteToken() =>
			@"
            DELETE FROM tg_access_token
            WHERE id_tg_account = @id
              AND deleted_at IS NULL;
            ";
	}
}
