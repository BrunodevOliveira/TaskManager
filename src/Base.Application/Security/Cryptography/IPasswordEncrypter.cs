namespace Base.Application.Security.Cryptography;

public interface IPasswordEncrypter
{
    string Encrypt(string password);
}