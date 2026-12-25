using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone_Data.DTO.Warehouse
{
    public class WhToEdit
    {
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public double Area { get; set; }
    }
}
