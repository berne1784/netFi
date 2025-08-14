using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CapaMD5
{
    public class clsMD5
    {
        public string CalculateFileHash(string filename, Algorithm alg)
        {
            HashAlgorithm hash = GetHashProvider(alg);
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);

            string resul = ArrayToString(hash.ComputeHash(fs));
            fs.Close();

            return resul;
        }

        private string ArrayToString(byte[] byteArray)
        {
            StringBuilder sb = new StringBuilder(byteArray.Length);

            for (int i = 0; i < byteArray.Length; i++)
            {
                sb.Append(byteArray[i].ToString("X2"));
            }
            return sb.ToString();
        }

        private HashAlgorithm GetHashProvider(Algorithm alg)
        {
            switch (alg)
            {
                case Algorithm.MD5:
                    return new MD5CryptoServiceProvider();
                case Algorithm.SHA1:
                    return new SHA1CryptoServiceProvider();
                case Algorithm.SHA256:
                    return new SHA256Managed();
                case Algorithm.SHA384:
                    return new SHA384Managed();
                case Algorithm.SHA512:
                    return new SHA512Managed();
                default:
                    throw new Exception("No es Valido...");
            }
        }

        public enum Algorithm
        {
            MD5,
            SHA1,
            SHA256,
            SHA384,
            SHA512
        }

    }
}
