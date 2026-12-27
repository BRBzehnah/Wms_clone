using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone_Data.DataModel.Error
{
    public enum ErrorType
    {
        NotFound,
        InternalException,
        CancelledRequest,
        BadRequest,
    }
}
