using ProgressLift.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProgressLift.Domain.Exceptions
{
    public class NotFoundProgressLiftException : ProgressLiftException
    {
        public NotFoundProgressLiftException() { }
        public NotFoundProgressLiftException(string message)
            : base(message) { }
        public NotFoundProgressLiftException(string message, Exception inner)
            : base(message, inner) { }
    }
}
