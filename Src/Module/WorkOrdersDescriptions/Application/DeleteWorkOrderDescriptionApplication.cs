using asiastencias_api.Src.Module.WorkOrderDescription.Domain;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrderDescription.Application
{
	public class DeleteWorkOrderDescriptionApplication
	{
		private readonly IWorkOrderDescriptionRepository workOrderDescriptionRepository;

		public DeleteWorkOrderDescriptionApplication(IWorkOrderDescriptionRepository _workOrderDescriptionRepository)
		{
			workOrderDescriptionRepository = _workOrderDescriptionRepository;
		}

		public async Task<ApiResponse<bool>> deleteWorkOrderDescriptions(IDeleteWorkOrderDescriptionInterface data)
		{
			try
			{
				if (data == null)
				{
					return new ApiResponse<bool>(
						false,
						"No se proporcionaron descripciones de órdenes de trabajo para eliminar.",
						400
					);
				}

				var result = await workOrderDescriptionRepository.deleteWorkOrderDescriptions(data);

				if (!result)
				{
					return new ApiResponse<bool>(
						false,
						"Error al eliminar descripciones de órdenes de trabajo.",
						500
					);
				}

				return new ApiResponse<bool>(
					true,
					"Descripciones de órdenes de trabajo eliminadas exitosamente.",
					200
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- APPLICATION.deleteWorkOrderDescriptions");
				return new ApiResponse<bool>(
					false,
					"Error al eliminar descripciones de órdenes de trabajo.",
					400
				);
			}
		}
	}
}