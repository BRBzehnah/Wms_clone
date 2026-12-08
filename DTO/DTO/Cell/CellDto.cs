using System;
using System.Collections.Generic;
using System.Text;
using Wms_clone.DataModel;

namespace Wms_clone.Data.DTO.Cell
{
    public class CellDto:ICommonObject
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Barcode { get; set; }
        public int? Row { get; set; }
        public int? Rack { get; set; }
        public int ZoneId { get; set; }
        public bool IsBlocked { get; set; }

        public CellDto() { }
        public CellDto(int id, string name, string? barcode, int? row, int? rack, int zoneId, bool isBlocked = false, string? description = "")
        {
            Id = id;
            Name = name;
            Description = description;
            Barcode = barcode;
            Row = row;
            Rack = rack;
            ZoneId = zoneId;
            IsBlocked = isBlocked;
        }
    }
}
