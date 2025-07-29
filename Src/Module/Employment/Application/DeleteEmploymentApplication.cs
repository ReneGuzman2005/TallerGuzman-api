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

		public async Task<ApiResponse<ApiResponseId>> deleteEmployment(IDeleteEmploymentInterface data)
		{
			try
			{
				var result = await EmploymentRepository.deleteEmployment(data);
				if (!result)
				{
					return new ApiResponse<ApiResponseId>(
						false,
						"Empleado no encontrado",
						500
					);

				}
				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						201
					);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiResponseId>(
					false,
					"datos no eliminados.",
					400
				);
			}
		}
	}
}
