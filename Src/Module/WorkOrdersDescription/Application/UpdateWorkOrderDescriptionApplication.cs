using asiastencias_api.Src.Module.WorkOrderDescription.Domain;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrderDescription.Application
{
	public class UpdateWorkOrderDescriptionApplication
	{
		private readonly IWorkOrderDescriptionRepository workOrderDescriptionRepository;

		public UpdateWorkOrderDescriptionApplication(IWorkOrderDescriptionRepository _workOrderDescriptionRepository)
		{
			workOrderDescriptionRepository = _workOrderDescriptionRepository;
		}

		public async Task<ApiResponse<bool>> updateWorkOrderDescriptions(List<IUpdateWorkOrderDescriptionInterface> data)
		{
			try
			{
				if (data == null || data.Count == 0)
				{
					return new ApiResponse<bool>(
						false,
						"No se proporcionaron descripciones de órdenes de trabajo para actualizar.",
						400
					);
				}

				var result = await workOrderDescriptionRepository.updateWorkOrderDescriptions(data);

				if (!result)
				{
					return new ApiResponse<bool>(
						false,
						"Error al actualizar descripciones de órdenes de trabajo.",
						500
					);
				}

				return new ApiResponse<bool>(
					true,
					"Descripciones de órdenes de trabajo actualizadas exitosamente.",
					200
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- APPLICATION.updateWorkOrderDescriptions");
				return new ApiResponse<bool>(
					false,
					"Error al actualizar descripciones de órdenes de trabajo.",
					400
				);
			}
		}
	}
}