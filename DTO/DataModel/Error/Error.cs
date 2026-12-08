using System;
using System.Collections.Generic;
using System.Text;

namespace Wms_clone_Data.DataModel.Error
{
    public class Error
    {
        public ErrorType Type { get; }
        public Exception? Exception { get; }
        public string Message { get; }
        public DateTime Timestamp { get; }

        public Error(ErrorType type, string message, Exception? ex = null)
        {
            Type = type;
            Message = message;
            this.Exception = ex;
            Timestamp = DateTime.UtcNow;
        }

    }
}
