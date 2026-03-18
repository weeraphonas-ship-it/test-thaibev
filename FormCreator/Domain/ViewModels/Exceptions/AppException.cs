using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.ViewModels.Exceptions
{
    public class AppException : Exception
    {
        public int StatusCode { get; }
        public List<string> ErrorMessages { get; } = new List<string>();

        public AppException() { }
        public AppException(string errorMessage, int statusCode = 500)
            : base(errorMessage)
        {
            StatusCode = statusCode;
            ErrorMessages.Add(errorMessage);
        }

        public void AddError(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                ErrorMessages.Add(message);
            }
        }

        public void ThrowIfError()
        {
            if (ErrorMessages.Any())
            {
                throw this;
            }
        }
    }
}