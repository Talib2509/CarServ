using FluentValidation.Results;
using System.Collections.Generic;

namespace App.CORE.Extensions.Exception
{
    public class ValidationErrorDetails : ErrorDetails
    {
        public IEnumerable<ValidationFailure> ValidationErrors { get; set; }
    }
}
