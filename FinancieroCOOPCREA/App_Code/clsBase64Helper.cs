using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

public static class clsBase64Helper
{

    private static readonly byte[] Key = Encoding.UTF8.GetBytes("X9f7#1Lp!qRs4D8Z"); // 16 bytes = 128 bits clave (usa tu clave segura)
    private static readonly byte[] IV = Encoding.UTF8.GetBytes("n@5mQw!Pz1Rx8T0v");  // 16 bytes IV (usa un IV seguro y variable)


    public static string TextoABase64(string plainText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;
            aes.Padding = PaddingMode.PKCS7;

            using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // Codificar en Base64 URL-safe (sin caracteres especiales)
                string base64 = Convert.ToBase64String(encryptedBytes);
                string base64Url = base64.Replace('+', '-').Replace('/', '_').TrimEnd('=');
                return base64Url;
            }
        }
    }
    
    public static string Base64ATexto(string encryptedBase64Url)
    {
        // Restaurar padding
        int padding = 4 - (encryptedBase64Url.Length % 4);
        if (padding < 4)
            encryptedBase64Url = encryptedBase64Url.PadRight(encryptedBase64Url.Length + padding, '=');

        // Convertir a Base64 estándar
        string base64 = encryptedBase64Url.Replace('-', '+').Replace('_', '/');

        byte[] encryptedBytes = Convert.FromBase64String(base64);

        using (Aes aes = Aes.Create())
        {
            aes.Key = Key;
            aes.IV = IV;
            aes.Padding = PaddingMode.PKCS7;

            using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
            {
                byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }
}