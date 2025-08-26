using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class CryptoHelper
{
  private static readonly string _key = "0123456789abcdef0123456789abcdef"; // 32 chars simples
  private static readonly string _iv = "abcdef9876543210"; // 16 chars simples

  // Método de criptografia
  public static string Encrypt(string plainText)
  {
    using var aesAlg = Aes.Create();
    aesAlg.Key = Encoding.UTF8.GetBytes(_key);
    aesAlg.IV = Encoding.UTF8.GetBytes(_iv);

    using var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);
    using var msEncrypt = new MemoryStream();
    using var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
    using var swEncrypt = new StreamWriter(csEncrypt);
    swEncrypt.Write(plainText);
    swEncrypt.Close();
    return Convert.ToBase64String(msEncrypt.ToArray());
  }

  // Método de descriptografia
  public static string Decrypt(string cipherText)
  {
    Console.WriteLine($"Key bytes: {Encoding.UTF8.GetBytes(_key).Length}");
    Console.WriteLine($"IV bytes: {Encoding.UTF8.GetBytes(_iv).Length}");

    using var aesAlg = Aes.Create();
    aesAlg.Key = Encoding.UTF8.GetBytes(_key);
    aesAlg.IV = Encoding.UTF8.GetBytes(_iv);

    using var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
    using var msDecrypt = new MemoryStream(Convert.FromBase64String(cipherText));
    using var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
    using var srDecrypt = new StreamReader(csDecrypt);
    return srDecrypt.ReadToEnd();
  }
}
