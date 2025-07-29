using asiastencias_api.Src.Module.WorkOrderDescription.Domain;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Models;
using asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models.Querys;


namespace asiastencias_api.Src.Module.WorkOrderDescription.Infrastructure.Models
{
	public class WorkOrderDescriptionModel : IWorkOrderDescriptionRepository
	{
		public readonly Idb db;

		public WorkOrderDescriptionModel(Idb _db)
		{
			db = _db;
		}

		public async Task<ICreateWorkOrderDescriptionResultInterface> createWorkOrderDescriptions(List<ICreateWorkOrderDescriptionInterface> data)
		{
			try
			{
				using var connection = db.db();
				int? lastId = null;

				foreach (var item in data)
				{
					var parameters = new CreateWorkOrderDescriptionModel
					{
						description = item.description,
						amount = item.amount,
						idWorkOrder = item.idWorkOrder
					};

					lastId = await connection.ExecuteScalarAsync<int?>(CreateWorkOrderDescriptionQuery.CreateWorkOrderDescription(), parameters);
				}

				return new CreateWorkOrderDescriptionResultModel
				{
					success = lastId != null,
					id = lastId
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createWorkOrderDescription");
				throw;
			}
		}

		public async Task<List<IReadWorkOrderDescriptionResultInterface>> readWorkOrderDescriptions(IReadWorkOrderDescriptionInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new
				{
					idWorkOrder = data.idWorkOrder
				};

				var result = await connection.QueryAsync<ReadWorkOrderDescriptionResultModel>(ReadWorkOrderDescriptionQuery.ReadWorkOrderDescriptionsByWorkOrderId(), parameters);

				return result.ToList<IReadWorkOrderDescriptionResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readWorkOrderDescriptions");
				throw;
			}
		}

		public async Task<bool> updateWorkOrderDescriptions(List<IUpdateWorkOrderDescriptionInterface> data)
		{
			try
			{
				using var connection = db.db();
				int totalRowsAffected = 0;

				foreach (var item in data)
				{
					var parameters = new UpdateWorkOrderDescriptionModel
					{
						id = item.id,
						description = item.description,
						amount = item.amount,
						idWorkOrder = item.idWorkOrder
					};

					totalRowsAffected += await connection.ExecuteAsync(UpdateWorkOrderDescriptionQuery.UpdateWorkOrderDescription(), parameters);
				}

				return totalRowsAffected > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.updateWorkOrderDescription");
				throw;
			}
		}

		public async Task<bool> deleteWorkOrderDescriptions(IDeleteWorkOrderDescriptionInterface data)
		{
			try
			{
				using var connection = db.db();
				var parameters = new
				{
					id = data.id
				};
				var result = await connection.ExecuteAsync(DeleteWorkOrderDescriptionQuery.DeleteWorkOrderDescription(), parameters);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteWorkOrderDescription");
				throw;
			}
		}

		public async Task<bool> deleteWorkOrderDescriptionsByWorkOrder(IDeleteWorkOrderDescriptionByWorkOrderInterface data)
		{
			try
			{
				using var connection = db.db();
				var parameters = new
				{
					idWorkOrder = data.idWorkOrder
				};
				var result = await connection.ExecuteAsync(DeleteWorkOrderDescriptionByWorkOrderQuery.DeleteWorkOrderDescriptionsByWorkOrder(), parameters);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteWorkOrderDescriptionsByWorkOrder");
				throw;
			}
		}
	}
}