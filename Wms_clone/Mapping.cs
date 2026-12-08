using Wms_clone.Data.DTO.Cell;
using Wms_clone.Data.DataModel;
using Wms_clone.Data.Models;
using Wms_clone.DataModel;
using Wms_clone_Data.DTO;
using Wms_clone_Data.DTO.Cell;

namespace Wms_clone
{
    public static class Mapping
    {
        public static ShortDtoObject ToShortDto(ICommonObject obj)
        {
            return new ShortDtoObject
            {
                Id = obj.Id,
                Name = obj.Name
            };
        }
        public static CellDto CellToDto(Cell cell)
        {
            return new CellDto
            {
                Id = cell.Id,
                Name = cell.Name,
                Description = cell.Description,
                Barcode = cell.Barcode,
                Row = cell.Row,
                Rack = cell.Rack,
                ZoneId = cell.ZoneId,
                IsBlocked = cell.IsBlocked,
            };
        }
        public static Cell CellDDtoToCell(CellDto cellDto)
        {
            return new Cell
            {
                Id = cellDto.Id,
                Name = cellDto.Name,
                Description = cellDto.Description,
                Barcode = cellDto.Barcode,
                Row = cellDto.Row,
                Rack = cellDto.Rack,
                ZoneId = cellDto.ZoneId,
                IsBlocked = cellDto.IsBlocked,

            };
        }
        public static void ApplyUpdate(this Cell cell, CellPatchDto dto)
        {
            cell.Name = dto.Name.Trim();
            cell.Description = dto.Description?.Trim();
            cell.Barcode = dto.Barcode?.Trim();
            cell.ZoneId = dto.ZoneId;
        }

    }
}
