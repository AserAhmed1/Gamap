namespace GameStore.Core.Exceptions;

public class ValidationException : Exception
{
#region Constructor

    public ValidationException(string message) : base(message)
    {
    }



#endregion
}
