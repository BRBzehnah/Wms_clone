using Microsoft.EntityFrameworkCore;
using Wms_clone.Data;
using Wms_clone_Data.DataModel.Error;
using Wms_clone_Data.DTO;
using Wms_clone_Data.DTO.Cell;
using Wms_clone_Data.DTO.Warehouse;

namespace Wms_clone.Services
{
    public class WhService
    {
        private readonly AppDbContext _dbContext;
        public WhService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<ShortDtoObject?>> GetById(int id, CancellationToken ct)
        {
            try
            {
                var res = await _dbContext.Warehouses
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
        public async Task<Result> Create(WhToEdit WhDto, CancellationToken ct)
        {
            try
            {
                await _dbContext.Warehouses.AddAsync(Mapping.WhDtoToWarehouse(WhDto), ct);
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
        public async Task<Result> Delete(int id, CancellationToken ct)
        {
            try
            {
                var wh = await _dbContext.Warehouses.FirstOrDefaultAsync(w => w.Id == id, ct);

                if (wh is null)
                    return new Error(ErrorType.NotFound, $"Строка с ID:{id} не найдена");

                _dbContext.Warehouses.Remove(wh);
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
        public async Task<Result> Put(int id, WhToEdit whDto, CancellationToken ct)
        {
            try
            {
                var whModel = await _dbContext.Warehouses.FirstOrDefaultAsync(w => w.Id == id, ct);

                if (whModel is null)
                    return new Error(ErrorType.NotFound, $"Ячейка с ID: {id}, не найдена");

                whModel.ApplyUpdate(whDto);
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
