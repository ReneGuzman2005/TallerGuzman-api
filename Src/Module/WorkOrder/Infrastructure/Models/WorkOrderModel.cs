using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrder.Domain.Models;
using asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models.Querys;
using asiastencias_api.Src.Module.WorkOrders.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrders.Domain.Models;


namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Models
{
	public class WorkOrderModel : IWorkOrderRepository
	{
		public readonly Idb db;

		public WorkOrderModel(Idb _db)
		{
			db = _db;
		}

		public async Task<ICreateWorkOrderResultInterface> createWorkOrder(ICreateWorkOrderInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new CreateWorkOrderModel
				{
					status = data.status,
					idEmployment = data.idEmployment,
					idVehicleInformation = data.idVehicleInformation
				};

				var id = await connection.ExecuteScalarAsync<int?>(CreateWorkOrderQuery.CreateWorkOrder(), parameters);

				return new CreateWorkOrderResultModel
				{
					success = id != null,
					id = id,
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createWorkOrder");
				throw;
			}
		}

		public async Task<ICreateDocumentWorkOrderResultInterface> createDocumentWorkOrder(ICreateDocumentWorkOrderInterface data)
		{
			try
			{

				using var connection = db.db();
				var parameters = new CreateDocumentWorkOrderModel
				{
					idWorkOrder = data.idWorkOrder,
					document = data.document,
				};
				var id = await connection.ExecuteScalarAsync<int?>(CreateDocumentWorkOrderQuery.CreateDocumentWorkOrder(), parameters);

				return new CreateDocumentWorkOrderResultModel
				{
					success = id != null,
					id = id,
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createDocumentWorkOrder");
				throw;
			}
		}

		public async Task<List<IReadWorkOrderInterface>> readWorkOrder()
		{
			try
			{
				using var connection = db.db();

				var result = await connection.QueryAsync<ReadWorkOrderModel>(ReadWorkOrderQuery.ReadWorkOrder());

				return result.ToList<IReadWorkOrderInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readWorkOrder");
				throw;
			}
		}
		public async Task<IReadNumberWorkOrderResultInterface> readNumberWorkOrder()
		{
			try
			{
				using var connection = db.db();

				var result = await connection.ExecuteScalarAsync<int?>(ReadNumberWorkOrderQuery.ReadNumberWorkOrder());

				return new ReadNumberWorkOrderResultModel { numberWorkOrder = result };

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readNumberWorkOrder");
				throw;
			}
		}

		public async Task<List<IFilterWorkOrdersResultInterface>> filterWorkOrders(IFilterWorkOrdersInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new DynamicParameters();
				parameters.Add("plates", data.plates, DbType.String);
				parameters.Add("owner", data.owner, DbType.String);
				parameters.Add("employmentName", data.employmentName, DbType.String);
				parameters.Add("createdAt", data.createdAt, DbType.Date);


				var result = await connection.QueryAsync<FilterWorkOrdersResultModel>(FilterWorkOrderQuery.FilterWorkOrder(), parameters);

				return result.ToList<IFilterWorkOrdersResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.filterWorkOrders");
				throw;
			}
		}

		public async Task<bool> updateWorkOrder(IUpdateWorkOrderInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new UpdateWorkOrderModel
				{
					id = data.id,
					status = data.status,
					closureDate = data.closureDate,
					idEmployment = data.idEmployment,
					idVehicleInformation = data.idVehicleInformation
				};

				var result = await connection.ExecuteAsync(UpdateWorkOrderQuery.UpdateWorkOrder(), parameters);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.updateWorkOrder");
				throw;
			}
		}

		public async Task<bool> deleteWorkOrder(IDeleteWorkOrderInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new DeleteWorkOrderModel
				{
					id = data.id
				};

				var result = await connection.ExecuteAsync(DeleteWorkOrderQuery.DeleteWorkOrder(), parameters);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteWorkOrder");
				throw;
			}
		}

	}
}