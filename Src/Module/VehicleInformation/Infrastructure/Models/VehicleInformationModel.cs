using asiastencias_api.Src.Module.VehicleInformation.Domain;
using asiastencias_api.Src.Module.VehicleInformation.Domain.Interfaces;
using asiastencias_api.Src.Module.VehicleInformation.Domain.Models;
using asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models.Querys;


namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Models
{
	public class VehicleInformationModel : IVehicleInformationRepository
	{
		public readonly Idb db;

		public VehicleInformationModel(Idb _db)
		{
			db = _db;
		}

		public async Task<ICreateVehicleInformationResultInterface> createVehicleInformation(ICreateVehicleInformationInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new CreateVehicleInformationModel
				{
					plates = data.plates,
					owner = data.owner,
					description = data.description
				};

				var id = await connection.ExecuteScalarAsync<int?>(CreateVehicleInformationQuery.CreateVehicleInformation(), parameters);

				return new CreateVehicleInformationResultModel
				{
					success = id != null,
					id = id,
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createVehicleInformation");
				throw;
			}
		}

		public async Task<IReadVehicleInformationResultInterface> readVehicleInformation(IReadVehicleInformationInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new ReadVehicleInformationModel
				{
					searchTerm = data.searchTerm,
				};

				var result = await connection.QueryFirstOrDefaultAsync<ReadVehicleInformationResultModel>(ReadVehicleInformationQuery.ReadVehicleInformation(), parameters);

				return result;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readVehicleInformation");
				throw;
			}
		}

		public async Task<List<IReadAllVehicleInformationResultInterface>> readAllVehicleInformation()
		{
			try
			{
				using var connection = db.db();

				var result = await connection.QueryAsync<ReadAllVehicleInformationModel>(ReadAllVehicleInformationQuery.ReadAllVehicleInformation());

				return result.ToList<IReadAllVehicleInformationResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readAccount");
				throw;
			}
		}

		public async Task<bool> updateVehicleInformation(IUpdateVehicleInformationInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new UpdateVehicleInformationModel
				{
					id = data.id,
					plates = data.plates,
					owner = data.owner,
					description = data.description
				};

				var result = await connection.ExecuteAsync(UpdateVehicleInformationQuery.UpdateVehicleInformation(), parameters);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.updateVehicleInformation");
				throw;
			}
		}

		public async Task<bool> deleteVehicleInformation(IDeleteVehicleInformationInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new DeleteVehicleInformationModel
				{
					id = data.id
				};

				var result = await connection.ExecuteAsync(DeleteVehicleInformationQuery.DeleteVehicleInformation(), parameters);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteVehicleInformation");
				throw;
			}
		}
	}
}