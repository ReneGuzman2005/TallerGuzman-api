using asiastencias_api.Src.Module.WorkOrderDescription.Domain;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrderDescription.Application
{
	public class ReadWorkOrderDescriptionApplication
	{
		private readonly IWorkOrderDescriptionRepository workOrderDescriptionRepository;

		public ReadWorkOrderDescriptionApplication(IWorkOrderDescriptionRepository _workOrderDescriptionRepository)
		{
			workOrderDescriptionRepository = _workOrderDescriptionRepository;
		}

		public async Task<ApiResponse<List<IReadWorkOrderDescriptionResultInterface>>> readWorkOrderDescriptions(IReadWorkOrderDescriptionInterface data)
		{
			try
			{
				var result = await workOrderDescriptionRepository.readWorkOrderDescriptions(data);

				if (result == null || result.Count == 0)
				{
					return new ApiResponse<List<IReadWorkOrderDescriptionResultInterface>>(
						false,
						"No se encontraron descripciones de órdenes de trabajo para el ID de orden de trabajo proporcionado.",
						404
					);
				}

				return new ApiResponse<List<IReadWorkOrderDescriptionResultInterface>>(
					true,
					"Descripciones de órdenes de trabajo encontradas exitosamente.",
					200,
					result
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- APPLICATION.readWorkOrderDescriptions");
				return new ApiResponse<List<IReadWorkOrderDescriptionResultInterface>>(
					false,
					"Error al buscar descripciones de órdenes de trabajo.",
					400
				);
			}
		}
	}
}