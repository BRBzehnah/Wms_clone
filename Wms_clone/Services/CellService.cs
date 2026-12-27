using Microsoft.EntityFrameworkCore;
using System.Text;
using Wms_clone.Data;
using Wms_clone.Data.DTO.Cell;
using Wms_clone_Data.DataModel.Error;
using Wms_clone_Data.DTO;
using Wms_clone_Data.DTO.Cell;
using Wms_clone_Data.DTO.Zones;

namespace Wms_clone.Services
{
    public class CellService
    {
        private readonly AppDbContext _dbContext;
        public CellService(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        private static Result IsValidToCreate(CellToEdit dto)
        {
            StringBuilder builder = new StringBuilder();
            if (string.IsNullOrWhiteSpace(dto.Name))
                builder.Append($"Поле {nameof(dto.Name)} не заполнено;");
            if (dto.ZoneId == 0)
                builder.Append($"Поле {nameof(dto.ZoneId)} не заполнено;");

            if (string.IsNullOrEmpty(builder.ToString()))
                return Result.Success();

            return new Error(ErrorType.BadRequest, builder.ToString());
        }

        public async Task<Result<List<ShortDtoObject>>> GetCellsByZone( int zoneId, CancellationToken ct)
        {
            try
            {
                var res = await _dbContext.Cells
                        .AsNoTracking().Where(c => c.Zone.Id == zoneId)
                        .Select(c => new ShortDtoObject { Id = c.Id, Name = c.Name }).ToListAsync(ct);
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
        public async Task<Result<ShortDtoObject?>> GetById(int id, CancellationToken ct)
        {
            try
            {
                var res = await _dbContext.Cells
                                 .AsNoTracking().Where(c => c.Id == id).Select(c => new ShortDtoObject
                                 {
                                     Id = c.Id,
                                     Name = c.Name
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
        public async Task<Result> Create(CellToEdit cellDto, CancellationToken ct)
        {
            var res = IsValidToCreate(cellDto);
            if (res.IsSuccess)
            {
                try
                {
                    await _dbContext.Cells.AddAsync(Mapping.CellDtoToCell(cellDto), ct);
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
                var cell = await _dbContext.Cells.FirstOrDefaultAsync(c => c.Id == id, ct);

                if (cell is null)
                    return new Error(ErrorType.NotFound, $"Строка с ID:{id} не найдена");

                _dbContext.Cells.Remove(cell);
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
        public async Task<Result> Put(int id, CellToEdit cellDto, CancellationToken ct)
        {
            try
            {
                var cellModel = await _dbContext.Cells.FirstOrDefaultAsync(c => c.Id == id, ct);

                if (cellModel is null)
                    return new Error(ErrorType.NotFound, $"Ячейка с ID: {id}, не найдена");

                bool zoneExist = await _dbContext.Zones.AsNoTracking().AnyAsync(z => z.Id == cellDto.ZoneId, ct);
                if (!zoneExist)
                    return new Error(ErrorType.NotFound, $"Указанная зона с ID: {cellDto.ZoneId} не найдена");

                cellModel.ApplyUpdate(cellDto);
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
