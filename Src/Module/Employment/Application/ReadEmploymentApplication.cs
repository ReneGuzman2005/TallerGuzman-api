using asiastencias_api.Src.Module.Employment.Domain;
using asiastencias_api.Src.Module.Employment.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Employment.Application
{
	public class ReadAllEmploymentApplication
	{
		private readonly IEmploymentRepository EmploymentRepository;

		public ReadAllEmploymentApplication(IEmploymentRepository _employmentRepository)
		{
			EmploymentRepository = _employmentRepository;
		}

		public async Task<ApiResponse<List<IReadAllEmploymentResultInterface>>> readAllEmployment()
		{
			try
			{
				var resultList = await EmploymentRepository.readAllEmployment();

				return new ApiResponse<List<IReadAllEmploymentResultInterface>>(
					true,
					"Exit",
					201,
					resultList
				);

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<List<IReadAllEmploymentResultInterface>>(
					false,
					"Error al buscar Empleados.",
					400
				);
			}
		}
	}
}

