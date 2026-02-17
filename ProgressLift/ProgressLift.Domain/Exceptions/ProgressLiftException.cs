namespace ProgressLift.Domain.Exceptions
{
    public class ProgressLiftException : Exception
    {
        public ProgressLiftException() { }

        public ProgressLiftException(string message) : base(message) { }

        public ProgressLiftException(string message, Exception inner) : base(message, inner) { }
    }
}

