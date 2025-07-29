using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrders.Domain.Models;


namespace asiastencias_api.Src.Module.WorkOrder.Application
{
	public class CreateWorkOrderApplication
	{
		private readonly IWorkOrderRepository WorkOrderRepository;
		private readonly CloudinaryService cloudinaryService;

		public CreateWorkOrderApplication(IWorkOrderRepository _workOrderRepository, CloudinaryService _cloudinaryService)
		{
			WorkOrderRepository = _workOrderRepository;
			cloudinaryService = _cloudinaryService;
		}

		public async Task<ApiResponse<ApiResponseId>> createWorkOrder(ICreateWorkOrderInterface data)
		{
			try
			{
				var result = await WorkOrderRepository.createWorkOrder(data);

				if (!result.success)
				{
					return new ApiResponse<ApiResponseId>
						(
							false,
							"Error al insertar la Orden de Trabajo",
							500
						);
				}
				if (data.filePdf != null)
				{
					var pdfUrl = await cloudinaryService.UploadFileAsync(data.filePdf, "tallerGuzman_WorkOrders");

					var createDocumentWorkOrder = await WorkOrderRepository.createDocumentWorkOrder(
						new CreateDocumentWorkOrderModel
						{
							idWorkOrder = result.id,
							document = pdfUrl
						}
					);
				}
				return new ApiResponse<ApiResponseId>
					(
						true,
						"exit",
						201,
						new ApiResponseId { Id = result.id }
					);

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "WARNING");
				return new ApiResponse<ApiResponseId>(
					false,
					"Validación de negocio fallida al crear Orden de Trabajo.",
					400
				);
			}
		}
	}
}