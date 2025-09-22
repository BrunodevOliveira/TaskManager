using Base.Application.Security.Cryptography;

namespace Base.Infrastructure.Security.Cryptography;

public class BCryptPasswordEncrypter : IPasswordEncrypter
{
    public string Encrypt(string password)
    {
       return BCrypt.Net.BCrypt.HashPassword(password);
    }
}