// ISecurityServices.cs  (tres interfaces en un archivo, para no crear tres)
using ViamaticaApp.Api.Domain.Entities;

namespace ViamaticaApp.Api.Application.Interfaces;

public interface IEncryptionService
{
    string Encrypt(string plain);
    string Decrypt(string cipher);
    string Hash(string value);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user, string roleName);
}