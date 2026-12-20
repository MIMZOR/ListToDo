namespace ListToDo.Exceptions
{
    public class ValidationException : AppException
    {
        public ValidationException(string field, string message)
            : this(new Dictionary<string, string[]> { [field] = new[] { message } })
        {
        }

        public ValidationException(IDictionary<string, string[]> errors)
            : base("Ошибки валидации")
        {
            Errors = errors;
        }

        public IDictionary<string, string[]> Errors { get; }
    }
}
