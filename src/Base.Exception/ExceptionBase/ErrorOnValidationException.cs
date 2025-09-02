namespace Base.Exception.ExceptionBase;

// É criada quando alguma validação do FluentValidation (Casos de uso da camada Application) falha
public class ErrorOnValidationException : BaseException
{
    public List<string> Errors { get; set; }

    public ErrorOnValidationException(List<string> errorMessages)
    {
        Errors = errorMessages;
    }
}