using Microsoft.EntityFrameworkCore;
using System.Text;
using Wms_clone.Data;
using Wms_clone.Data.Models;
using Wms_clone_Data.DataModel.Error;
using Wms_clone_Data.DTO;
using Wms_clone_Data.DTO.Zones;

namespace Wms_clone.Services
{
    public class ZoneService
    {
        private readonly AppDbContext _dbContext;
        public ZoneService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private static Result IsValidToCreate(ZoneToEdit dto)
        {
            StringBuilder builder = new StringBuilder();
            if (string.IsNullOrWhiteSpace(dto.Name))
                builder.Append($"Поле {nameof(dto.Name)} не заполнено;");
            if (dto.WarehouseId == 0)
                builder.Append($"Поле {nameof(dto.WarehouseId)} не заполнено;");
            
            if(string.IsNullOrEmpty(builder.ToString()))
                return Result.Success();

            return new Error(ErrorType.BadRequest, builder.ToString());
        }

        public async Task<Result<ShortDtoObject?>> GetById(int id, CancellationToken ct)
        {
            try
            {
                var res = await _dbContext.Zones
                                 .AsNoTracking().Where(w => w.Id == id).Select(w => new ShortDtoObject
                                 {
                                     Id = w.Id,
                                     Name = w.Name
                                 }).FirstOrDefaultAsync(ct);
                if (res is null)
                    return new Error(ErrorType.NotFound, $"Сущность с id {id} не найдена в базе данных");
                return res;
            }
            catch (OperationCanceledException)
            {
                return new Error(ErrorType.CancelledRequest, "Операция отменена пользователем");
            }
            catch (Exception ex)
            {
                return new Error(ErrorType.InternalException, "Ошибка внутреннего сервиса", ex);
            }
        }
        public async Task<Result<List<ShortDtoObject>>> GetAllByWhId(int whId, CancellationToken ct)
        {
            try
            {
                var res = await _dbContext.Zones
                        .AsNoTracking().Where(z => z.Warehouse.Id == whId)
                        .Select(z => new ShortDtoObject { Id = z.Id, Name = z.Name }).ToListAsync(ct);
                return res;
            }
            catch (OperationCanceledException)
            {
                return new Error(ErrorType.CancelledRequest, "Операция отменена пользователем");
            }
            catch (Exception ex)
            {
                return new Error(ErrorType.InternalException, "Ошибка внутреннего сервиса", ex);
            }
        }
        public async Task<Result> Create(ZoneToEdit zoneDto, CancellationToken ct)
        {
            var res = IsValidToCreate(zoneDto);
            if (res.IsSuccess)
            {
                try
                {
                    await _dbContext.Zones.AddAsync(Mapping.ZoneDtoToZone(zoneDto), ct);
                    await _dbContext.SaveChangesAsync(ct);
                    return Result.Success();
                }
                catch (OperationCanceledException)
                {
                    return new Error(ErrorType.CancelledRequest, "Операция отменена пользователем");
                }
                catch (Exception ex)
                {
                    return new Error(ErrorType.InternalException, "Ошибка внутреннего сервиса", ex);
                }
            }
            return res;
        }
        public async Task<Result> Delete(int id, CancellationToken ct)
        {
            try
            {
                var zone = await _dbContext.Zones.FirstOrDefaultAsync(z => z.Id == id, ct);

                if (zone is null)
                    return new Error(ErrorType.NotFound, $"Строка с ID:{id} не найдена");

                _dbContext.Zones.Remove(zone);
                await _dbContext.SaveChangesAsync(ct);
                return Result.Success();
            }
            catch (OperationCanceledException)
            {
                return new Error(ErrorType.CancelledRequest, "Операция отменена пользователем");
            }
            catch (Exception ex)
            {
                return new Error(ErrorType.InternalException, "Ошибка внутреннего сервиса", ex);
            }
        }
        public async Task<Result> Put(int id, ZoneToEdit zoneDto, CancellationToken ct)
        {
            try
            {
                var zoneModel = await _dbContext.Zones.FirstOrDefaultAsync(w => w.Id == id, ct);

                if (zoneModel is null)
                    return new Error(ErrorType.NotFound, $"Ячейка с ID: {id}, не найдена");

                zoneModel.ApplyUpdate(zoneDto);
                await _dbContext.SaveChangesAsync(ct);
                return Result.Success();
            }
            catch (OperationCanceledException)
            {
                return new Error(ErrorType.CancelledRequest, "Операция отменена пользователем");
            }
            catch (Exception ex)
            {
                return new Error(ErrorType.InternalException, "Ошибка внутреннего сервиса", ex);
            }
        }
    }
}
