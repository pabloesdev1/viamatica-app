using System.Security.Cryptography;
using System.Text;
using ViamaticaApp.Api.Application.Interfaces;

namespace ViamaticaApp.Api.Infrastructure.Security;

public class AesEncryptionService : IEncryptionService
{
    private readonly byte[] _key;

    public AesEncryptionService(IConfiguration cfg) =>
        _key = Convert.FromBase64String(cfg["Security:AesKey"]!);

    public string Encrypt(string plain)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();
        var data = Encoding.UTF8.GetBytes(plain);
        using var enc = aes.CreateEncryptor();
        var cipher = enc.TransformFinalBlock(data, 0, data.Length);
        return Convert.ToBase64String(aes.IV.Concat(cipher).ToArray());
    }

    public string Decrypt(string text)
    {
        var all = Convert.FromBase64String(text);
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = all[..16];
        using var dec = aes.CreateDecryptor();
        return Encoding.UTF8.GetString(dec.TransformFinalBlock(all, 16, all.Length - 16));
    }

    public string Hash(string value)
    {
        using var h = new HMACSHA256(_key);
        return Convert.ToHexString(h.ComputeHash(Encoding.UTF8.GetBytes(value.Trim().ToLowerInvariant())));
    }
}