namespace Inventory.Application.Common.Exceptions
{
    public class ValidationException : Exception
    {
        public IDictionary<string, string[]> Errors { get; }
        
        public ValidationException(IDictionary<string, string[]> errors)
            : base("one or more validation errors occurred")
        {
            Errors = new Dictionary<string, string[]>(errors);
        }

        public ValidationException(string field, params string[] messages)
            : this(new Dictionary<string, string[]> { [field] = messages })
        {
        }
    }
}
