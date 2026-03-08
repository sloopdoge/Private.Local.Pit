using System.Security.Cryptography;
using System.Text;
using API.Infrastructure.Interfaces;
using Microsoft.Extensions.Configuration;

namespace API.Infrastructure.Services;

public class AesPasswordEncryptor(IConfiguration configuration) : IPasswordEncryptor
{
    private readonly byte[] _key = Convert.FromBase64String(configuration["Crypto:Key"]!);
    private readonly byte[] _iv = Convert.FromBase64String(configuration["Crypto:IV"]!);

    public string Encrypt(string plainText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        var encryptor = aes.CreateEncryptor();
        var bytes = Encoding.UTF8.GetBytes(plainText);
        var encrypted = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);

        return Convert.ToBase64String(encrypted);
    }

    public string Decrypt(string cipherText)
    {
        using var aes = Aes.Create();
        aes.Key = _key;
        aes.IV = _iv;

        var decryptor = aes.CreateDecryptor();
        var bytes = Convert.FromBase64String(cipherText);
        var decrypted = decryptor.TransformFinalBlock(bytes, 0, bytes.Length);

        return Encoding.UTF8.GetString(decrypted);
    }
}