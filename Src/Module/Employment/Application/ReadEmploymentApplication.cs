using asiastencias_api.Src.Module.Employment.Domain;
using asiastencias_api.Src.Module.Employment.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Employment.Application
{
	public class ReadEmploymentApplication
	{
		private readonly IEmploymentRepository EmploymentRepository;

		public ReadEmploymentApplication(IEmploymentRepository _employmentRepository)
		{
			EmploymentRepository = _employmentRepository;
		}

		public async Task<ApiResponse<IReadEmploymentResultInterface>> readEmployment(IReadEmploymentInterface data)
		{
			try
			{
				var result = await EmploymentRepository.readEmployment(data);

				if (!result.isVerifi)
				{
					return new ApiResponse<IReadEmploymentResultInterface>(
						false,
						"Empleado no activo/verifiaca",
						404
					);
				}

				if (result == null)
				{
					return new ApiResponse<IReadEmploymentResultInterface>(
						false,
						"Empleado no encontrado",
						404
					);
				}

				return new ApiResponse<IReadEmploymentResultInterface>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<IReadEmploymentResultInterface>(
					false,
					"Error al buscar Empleado.",
					400
				);
			}
		}
	}
}

