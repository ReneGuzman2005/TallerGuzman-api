using asiastencias_api.Src.Module.Employment.Domain;
using asiastencias_api.Src.Module.Employment.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Employment.Application
{
	public class DeleteEmploymentApplication
	{
		private readonly IEmploymentRepository EmploymentRepository;

		public DeleteEmploymentApplication(IEmploymentRepository _employmentRepository)
		{
			EmploymentRepository = _employmentRepository;
		}

		public async Task<ApiResponse<ApiRespondeId>> deleteEmployment(IDeleteEmploymentInterface data)
		{
			try
			{
				var result = await EmploymentRepository.deleteEmployment(data);
				if (!result)
				{
					return new ApiResponse<ApiRespondeId>(
						false,
						"Empleado no encontrado",
						500
					);

				}
				return new ApiResponse<ApiRespondeId>
					(
						true,
						"exit",
						201
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiRespondeId>(
					false,
					"datos no eliminados.",
					400
				);
			}
		}
	}
}
