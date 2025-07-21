using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;
using asiastencias_api.Src.Module.EmploymentSalary.Domain;

namespace asiastencias_api.Src.Module.EmploymentSalary.Application
{
	public class ReadEmploymentsSalaryApplication
	{
		private readonly IEmploymentSalaryRepository EmploymentSalaryRepository;

		public ReadEmploymentsSalaryApplication(IEmploymentSalaryRepository _EmploymentSalaryRepository)
		{
			EmploymentSalaryRepository = _EmploymentSalaryRepository;
		}

		public async Task<ApiResponse<List<IReadEmploymentsSalaryResultInterface>>> readEmploymentSalary()
		{

			try
			{
				var result = await EmploymentSalaryRepository.readEmploymentsSalary();

				if (result == null)
				{
					return new ApiResponse<List<IReadEmploymentsSalaryResultInterface>>(
						false,
						"salarios no encontrados",
						404
					);
				}

				return new ApiResponse<List<IReadEmploymentsSalaryResultInterface>>(
					true,
					"exit",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<List<IReadEmploymentsSalaryResultInterface>>(
					false,
					"Error al buscar salarios.",
					400
				);
			}
		}
	}
}
