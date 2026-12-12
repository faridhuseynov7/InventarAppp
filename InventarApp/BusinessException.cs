using System;

namespace InventarApp
{
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
