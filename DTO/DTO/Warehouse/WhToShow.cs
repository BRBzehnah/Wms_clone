using System;
using System.Collections.Generic;
using System.Text;
using Wms_clone.Data.DataModel;

namespace Wms_clone_Data.DTO.Warehouse
{
    public class WhToShow
    {
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string? Description { get; init; }
        public double Area { get; init; }
    }
}
