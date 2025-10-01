namespace Base.Exception.ExceptionBase;

public abstract class BaseException : SystemException
{
    // Adicionar este construtor
    protected BaseException(string message) : base(message) { }

    // Manter o construtor vazio para outras exceções que não têm mensagem
    protected BaseException() { } 
}