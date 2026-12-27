using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone_Data.DTO.Zones
{
    public class ZoneToShow
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string? Description { get; init; }
        public int WarehouseId { get; init; }
    }
}
