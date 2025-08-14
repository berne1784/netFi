using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CapaRepositoryDB
{
    public class Encryption
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static string Decrypt(byte[] cipherText, byte[] Key, byte[] IV)
        {
            try
            {
                string plaintext = null;
                // Create AesManaged    
                using (AesManaged aes = new AesManaged())
                {
                    // Create a decryptor    
                    ICryptoTransform decryptor = aes.CreateDecryptor(Key, IV);
                    // Create the streams used for decryption.    
                    using (MemoryStream ms = new MemoryStream(cipherText))
                    {
                        // Create crypto stream    
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            // Read crypto stream    
                            using (StreamReader reader = new StreamReader(cs))
                                plaintext = reader.ReadToEnd();
                        }
                    }
                }
                return plaintext;

            }
            catch (Exception exc)
            {
                log.Error($"Error al ejecutar desencriptacion => {exc.ToString()}");
                throw exc;
            }
        }

        public static string getConString()
        {
            var conStringCrea = ConfigurationManager.AppSettings["ConnStringCrea"];
            var key = ConfigurationManager.AppSettings["key"];
            var iv = ConfigurationManager.AppSettings["iv"];

            if ((conStringCrea == null || conStringCrea.Length == 0)
                || (key == null || key.Length == 0)
                || (iv == null || iv.Length == 0))
            {
                log.Error($"No se encontraron los parametros de conexion a la base de datos Crea.");
                throw new Exception("No se encontraron los parametros de conexion a la base de datos Crea.");
            }

            byte[] keyBytes = Encryption.stringToByteArray(key);
            byte[] ivBytes = Encryption.stringToByteArray(iv);
            byte[] conStringBytes = Encryption.stringToByteArray(conStringCrea);

            string conStringClean = Encryption.Decrypt(conStringBytes, keyBytes, ivBytes);

            return conStringClean;
        }

        public static string byteArrayToString(byte[] value)
        {
            string result = Convert.ToBase64String(value);

            return result;
        }
        public static byte[] stringToByteArray(string value)
        {
            byte[] result = Convert.FromBase64String(value);

            return result;
        }
    }
}
