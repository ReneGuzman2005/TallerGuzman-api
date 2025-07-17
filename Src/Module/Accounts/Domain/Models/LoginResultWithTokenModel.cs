using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;

public class LoginResultWithModel : ILoginResultInterface
{
	public bool success { get; set; }
	public int? idAccount { get; set; }
	public string username { get; set; }
	public string? passwordHash { get; set; }
	public bool isActive { get; set; }
	public int? idAppRole { get; set; }
	public string? accessToken { get; set; }
}
public class LogintWithModel : ILoginInterface
{
	public string username { get; set; }
	public string password { get; set; }

}
