using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone_Data.DTO.Zones
{
    public class ZoneToEdit
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public int WarehouseId { get; set; }
    }
}
