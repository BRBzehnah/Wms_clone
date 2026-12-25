using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone.Data.DataModel
{
    public interface IShortDto
    {
        public int Id { get; }
        public string Name { get; set; }
    }
}
