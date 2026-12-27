using Wms_clone.Data.DTO.Cell;
using Wms_clone.Data.DataModel;
using Wms_clone.Data.Models;
using Wms_clone.DataModel;
using Wms_clone_Data.DTO;
using Wms_clone_Data.DTO.Cell;
using Wms_clone_Data.DTO.Warehouse;
using Wms_clone_Data.DTO.Zones;

namespace Wms_clone
{
    public static class Mapping
    {
        public static ShortDtoObject ToShortDto(IShortDto dto)
        {
            return new ShortDtoObject
            {
                Id = dto.Id,
                Name = dto.Name
            };
        }
        #region Cell
        public static CellToShow CellToDto(Cell cell)
        {
            return new CellToShow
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
        public static Cell CellDtoToCell(CellToEdit cellDto)
        {
            return new Cell
            {
                Name = cellDto.Name,
                Description = cellDto.Description,
                Barcode = cellDto.Barcode,
                Row = cellDto.Row,
                Rack = cellDto.Rack,
                ZoneId = cellDto.ZoneId,
                IsBlocked = cellDto.IsBlocked,

            };
        }
        public static void ApplyUpdate(this Cell cell, CellToEdit dto)
        {
            cell.Name = dto.Name.Trim();
            cell.Description = dto.Description?.Trim();
            cell.Barcode = dto.Barcode?.Trim();
            cell.ZoneId = dto.ZoneId;
        }
        #endregion
        #region Warehouse
        public static WhToShow WarehouseToDto(Warehouse warehouse)
        {
            return new WhToShow
            {
                Id = warehouse.Id,
                Name = warehouse.Name,
                Description= warehouse.Description,
                Area = warehouse.Area
            };
        }
        public static Warehouse WhDtoToWarehouse(WhToEdit warehouse)
        {
            return new Warehouse
            {
                Name = warehouse.Name,
                Description = warehouse.Description,
                Area = warehouse.Area,

            };
        }
        public static void ApplyUpdate(this Warehouse warehouse, WhToEdit dto)
        {
            warehouse.Name = dto.Name.Trim();
            warehouse.Description = dto.Description?.Trim();
            warehouse.Area = dto.Area;
        }
        #endregion
        #region Zone
        public static ZoneToShow ZoneToDto(Zone zone)
        {
            return new ZoneToShow
            {
                Id = zone.Id,
                Name = zone.Name,
                Description = zone.Description,
                WarehouseId = zone.Warehouse.Id,
            };
        }
        public static Zone ZoneDtoToZone(ZoneToEdit zone)
        {
            return new Zone
            {
                Name = zone.Name,
                Description = zone.Description,
                WarehouseId = zone.WarehouseId

            };
        }
        public static void ApplyUpdate(this Zone zone, ZoneToEdit dto)
        {
            zone.Name = dto.Name.Trim();
            zone.Description = dto.Description?.Trim();
            zone.WarehouseId = dto.WarehouseId;
        }
        #endregion
    }
}
