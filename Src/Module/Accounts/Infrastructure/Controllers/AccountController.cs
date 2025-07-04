
using asiastencias_api.Src.Module.Accounts.Application;
using asiastencias_api.Src.Module.Accounts.Domain.Models;
using asiastencias_api.Src.Module.Accounts.Infrastructure.Dtos;


namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Controllers
{
	public class AccountController : ControllerBase
	{

		private readonly CreateAccountApplication createAccountApplication;
		private readonly ReadAccountsApplication readAccountsApplication;
		private readonly UpdateAccountApplication updateAccountApplication;
		private readonly DeleteAccountApplication deleteAccountApplication;

		public AccountController
			(
				CreateAccountApplication _createAccountApp,
				ReadAccountsApplication _readAccountsApplication,
				UpdateAccountApplication _updateAccountApplication,
				DeleteAccountApplication _deleteAccountApplication
			)
		{
			createAccountApplication = _createAccountApp;
			readAccountsApplication = _readAccountsApplication;
			updateAccountApplication = _updateAccountApplication;
			deleteAccountApplication = _deleteAccountApplication;
		}

		[HttpPost]
		public async Task<IActionResult> CreateAccountController([FromBody] CreateAccountBodyDto bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);

			var element = new CreateAccountModel
			{
				fullName = bodyDtos.fullName,
				email = bodyDtos.email,
				username = bodyDtos.username,
				password = bodyDtos.password,
				phonePrefix = bodyDtos.phonePrefix,
				phone = bodyDtos.phone,
				idAppRole = bodyDtos.idAppRole,
				idAppGender = bodyDtos.idAppGender
			};

			var result = await createAccountApplication.CreateAccount(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpGet]
		public async Task<IActionResult> ReadAccounts()
		{
			var result = await readAccountsApplication.ReadAccount();
			return Ok(result);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateAccountController([FromRoute] UpdateAccountParamDtos paramDtos, [FromBody] UpdateAccountBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new UpdateAccountModel
			{
				id = paramDtos.id,
				fullName = bodyDtos.fullName,
				email = bodyDtos.email,
				username = bodyDtos.username,
				password = bodyDtos.password,
				phonePrefix = bodyDtos.phonePrefix,
				phone = bodyDtos.phone
			};
			var result = await updateAccountApplication.updateAccount(element);
			return StatusCode(result.StatusCode, result);
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteAccount([FromRoute] DeleteAccountParamDtos paramDtos, [FromBody] DeleteAccountBodyDtos bodyDtos)
		{
			if (!ModelState.IsValid)
				return BadRequest(ModelState);
			var element = new DeleteAccountModel
			{
				id = paramDtos.id,
				username = bodyDtos.username,
				password = bodyDtos.password,
			};
			var result = await deleteAccountApplication.deleteAccount(element);
			return StatusCode(result.StatusCode, result);
		}

	}
}
