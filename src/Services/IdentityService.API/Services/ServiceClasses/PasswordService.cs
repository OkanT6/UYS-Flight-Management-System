using System.Security.Cryptography;
using IdentityService.API.Services.Interfaces;

namespace IdentityService.API.Services.ServiceClasses;

public class PasswordService : IPasswordService
{
    private readonly int _iterations;
    private readonly int _saltSize;
    private readonly int _keySize;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

    public PasswordService(IConfiguration configuration)
    {
        _iterations = configuration.GetValue("PasswordHashing:Iterations", 100000);
        _saltSize = configuration.GetValue("PasswordHashing:SaltSize", 16);
        _keySize = configuration.GetValue("PasswordHashing:KeySize", 32);
    }

    public string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(_saltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, _iterations, Algorithm, _keySize);
        return $"{_iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        var parts = passwordHash.Split('.');
        if (parts.Length != 3) return false;

        var iterations = int.Parse(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var hash = Convert.FromBase64String(parts[2]);

        var testHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, hash.Length);
        return CryptographicOperations.FixedTimeEquals(hash, testHash);
    }

    /// <summary>
    /// Seed data için statik hash metodu
    /// </summary>
    public static string HashPasswordStatic(string password)
    {
        const int iterations = 100000;
        const int saltSize = 16;
        const int keySize = 32;

        var salt = RandomNumberGenerator.GetBytes(saltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, keySize);
        return $"{iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }
}