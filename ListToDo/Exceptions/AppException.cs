namespace ListToDo.Exceptions
{
    /// <summary>
    /// Базовое исключение приложения, для которого middleware формирует ProblemDetails.
    /// </summary>
    public abstract class AppException : Exception
    {
        protected AppException(string message) : base(message)
        {
        }
    }
}
