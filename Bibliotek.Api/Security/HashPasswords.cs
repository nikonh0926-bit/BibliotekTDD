using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace Bibliotek.Api.Security;

public class HashPasswords
{
    private const int SaltSize = 16;
    private const int HashSize = 32;

    // argon2id parameters
    private const int Iterations = 2;
    private const int MemorySize = 19456; // 19 MiB in KiB
    private const int Parallelism = 1;
    public static string HashAndSaltPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

        try
        {
            using var argon2 = new Argon2id(passwordBytes)
            {
              Salt = salt,
              DegreeOfParallelism  = Parallelism,
              MemorySize = MemorySize,
              Iterations = Iterations
            };

            byte[] hash = argon2.GetBytes(HashSize);

            // store algorithm, parameters, salt and hash together
            return $"$argon2id$v=19$m={MemorySize},t={Iterations},p={Parallelism}" +
                   $"${Convert.ToBase64String(salt)}" +
                   $"${Convert.ToBase64String(hash)}";
        }
        finally
        {
            CryptographicOperations.ZeroMemory(passwordBytes);
        }
    }
    public static bool VerifyPassword(string password, string storedHash)
    {
        if(string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
            return false;
        
        string[] parts = storedHash.Split('$');

        // validate the stored hash format and parameters
        if (parts.Length != 6 || parts[1] != "argon2id" || parts[2] != "v=19" || 
            parts[3] != $"m={MemorySize},t={Iterations},p={Parallelism}")
            return false;

        byte[] salt;
        byte[] expectedHash;

        try
        {
            salt = Convert.FromBase64String(parts[4]);
            expectedHash = Convert.FromBase64String(parts[5]);
        }
        catch (FormatException)
        {
            return false;
        }

        if(salt.Length != SaltSize || expectedHash.Length != HashSize)
            return false;

        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);

        try
        {
            using var argon2 = new Argon2id(passwordBytes)
            {
                Salt = salt,
                DegreeOfParallelism = Parallelism,
                MemorySize = MemorySize,
                Iterations = Iterations
            };

            byte[] actualHash = argon2.GetBytes(HashSize);

            return CryptographicOperations.FixedTimeEquals(
                actualHash,
                expectedHash
            );
        }
        finally
        {
            CryptographicOperations.ZeroMemory(passwordBytes);
        }
    }
}