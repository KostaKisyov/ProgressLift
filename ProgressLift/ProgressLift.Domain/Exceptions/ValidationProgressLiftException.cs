using ProgressLift.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressLift.Domain.Exceptions
{
    public class ValidationProgressLiftException : ProgressLiftException
    {
        public ValidationProgressLiftException() { }
        
        public ValidationProgressLiftException(string message)
            : base(message) { }

        public ValidationProgressLiftException(string message, Exception inner)
            : base(message, inner) { }
    }
}
