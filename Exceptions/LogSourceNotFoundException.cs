using System;

namespace Exceptions
{
    public class LogSourceNotFoundException : Exception
    {
        public LogSourceNotFoundException(string message)
            : base(message)
        {
        }
    }
}