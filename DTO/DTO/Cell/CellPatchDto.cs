using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone_Data.DTO.Cell
{
    public class CellPatchDto
    {
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Barcode { get; set; }
        public int? Row { get; set; }
        public int? Rack { get; set; }
        public int ZoneId { get; set; }
        public bool? IsBlocked { get; set; }
    }
}
