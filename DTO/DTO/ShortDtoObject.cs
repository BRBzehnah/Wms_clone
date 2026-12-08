using System;
using System.Collections.Generic;
using System.Text;
using Wms_clone.Data.DataModel;

namespace Wms_clone_Data.DTO
{
    public class ShortDtoObject : IShortDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}
