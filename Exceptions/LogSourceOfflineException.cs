using System;

namespace Exceptions
{
    public class LogSourceOfflineException : Exception
    {
        public LogSourceOfflineException(string message)
            : base(message)
        {
        }
    }
}