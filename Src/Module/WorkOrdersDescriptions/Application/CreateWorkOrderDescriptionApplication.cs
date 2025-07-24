using asiastencias_api.Src.Module.WorkOrderDescription.Domain;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrderDescription.Application
{
	public class CreateWorkOrderDescriptionApplication
	{
		private readonly IWorkOrderDescriptionRepository workOrderDescriptionRepository;

		public CreateWorkOrderDescriptionApplication(IWorkOrderDescriptionRepository _workOrderDescriptionRepository)
		{
			workOrderDescriptionRepository = _workOrderDescriptionRepository;
		}

		public async Task<ApiResponse<ICreateWorkOrderDescriptionResultInterface>> createWorkOrderDescriptions(List<ICreateWorkOrderDescriptionInterface> data)
		{
			try
			{
				if (data == null || data.Count == 0)
				{
					return new ApiResponse<ICreateWorkOrderDescriptionResultInterface>(
						false,
						"No se proporcionaron descripciones de órdenes de trabajo para crear.",
						400
					);
				}

				var result = await workOrderDescriptionRepository.createWorkOrderDescriptions(data);

				if (!result.success)
				{
					return new ApiResponse<ICreateWorkOrderDescriptionResultInterface>(
						false,
						"Error al insertar descripciones de órdenes de trabajo.",
						500
					);
				}

				return new ApiResponse<ICreateWorkOrderDescriptionResultInterface>(
					true,
					"Descripciones de órdenes de trabajo creadas exitosamente.",
					201
				);
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- APPLICATION.createWorkOrderDescriptions");
				return new ApiResponse<ICreateWorkOrderDescriptionResultInterface>(
					false,
					"Error al crear descripciones de órdenes de trabajo.",
					400
				);
			}
		}
	}
}