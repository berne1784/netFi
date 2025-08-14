using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Encriptar_Encripta : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    public string Base64Encode(string cadena)
    {
        byte[] cadenaByte = new byte[cadena.Length];
        cadenaByte = System.Text.Encoding.UTF8.GetBytes(cadena);
        string encodedCadena = Convert.ToBase64String(cadenaByte);
        return encodedCadena;
    }

    public string Base64Decode(string cadena)
    {
        var encoder = new System.Text.UTF8Encoding();
        var utf8Decode = encoder.GetDecoder();

        byte[] cadenaByte = Convert.FromBase64String(cadena);
        int charCount = utf8Decode.GetCharCount(cadenaByte, 0, cadenaByte.Length);
        char[] decodedChar = new char[charCount];
        utf8Decode.GetChars(cadenaByte, 0, cadenaByte.Length, decodedChar, 0);
        string result = new String(decodedChar);
        return result;
    }

    private static string descifrar(byte[] datosEnc, string xmlKeys)
    {
        RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
        rsa.FromXmlString(xmlKeys);

        byte[] datos = rsa.Decrypt(datosEnc, false);

        string res = Encoding.UTF8.GetString(datos);

        return res;
    }

    private static string clavesXML(string strPath)
    {
        string s;

        using (StreamReader sr = new StreamReader(strPath, Encoding.UTF8))
        {
            s = sr.ReadToEnd();
            sr.Close();
        }

        return s;
    }


    static public byte[] RSADecryption(byte[] Data, RSAParameters RSAKey, bool DoOAEPPadding)
    {
        try
        {
            byte[] decryptedData;
            using (RSACryptoServiceProvider RSA = new RSACryptoServiceProvider())
            {
                RSA.ImportParameters(RSAKey);
                decryptedData = RSA.Decrypt(Data, DoOAEPPadding);
            }
            return decryptedData;
        }
        catch (CryptographicException e)
        {
            Console.WriteLine(e.ToString());
            return null;
        }
    }


    //********************************ENCRIPTA RSA*****************************
    public static RSACryptoServiceProvider rsa;
    public static void inicializarRSA()
    {
        const string CONTAINER_NAME = "ContenedorRSA";

        CspParameters cspParams;
        cspParams = new CspParameters(1);	// PROV_RSA_FULL
        cspParams.Flags = CspProviderFlags.UseDefaultKeyContainer;
        cspParams.KeyContainerName = CONTAINER_NAME;

        // Instanciar el algoritmo de cifrado RSA

        rsa = new RSACryptoServiceProvider(cspParams);
    }

    public static string cargarLlavePrivada()
    {
       // StreamReader reader = new StreamReader("C:/vimasistem/webServices/servicio/Clave/privatekey.xml");
        //string publicPrivateKeyXML = reader.ReadToEnd();
        string publicPrivateKeyXML = "<RSAKeyValue><Modulus>/SB0Tq0nNTCF2UcWtXCRJEdW3hyRM+ngK7FkworT10BQTRsSHXDyHhK0gbiru4dS1u+b4MwzgGKZ1MwsxOg5zl6NwYMRwCTdt7FinNMT8OwA2p9UQsTZlht6kUT/DpVUP2CrdO9HZJkoe15dBZqkECkBBKkWAwh6b2U/RkGLi/M=</Modulus><Exponent>AQAB</Exponent><P>/pZuHsJ00Z59wuMyhiEf2hUnZ8eUA9lnVUEctLuWz66BYEqbVm8qOgfdV9w0q+67A3hPU5QhESd4Z+KCZaQ+mQ==</P><Q>/ofzD2EwX9F6OHLgcq0HfPhnp9R872lNT268/VIPRlJ6pKeIphyy4TyjR99Gb8Jy8P/XZ5WKuLaEhKZqS7eyaw==</Q><DP>5ksHc/WtHI1E78z7QA+os2qdSahkgRLhAWKz590k79rIF2WFnKtUREgm9jowvzJlox7qiw0c2Fqe9UIVeIIZSQ==</DP><DQ>Qm2YsdrblSZGj5TrnwIpgiQSaWq7cIA6/RAZosNX2TKNb4uJzlCPHtmEg61x5JkLBnq+7PnKSorX6wbDlx9KIQ==</DQ><InverseQ>kK838b6G/tQsNyeEJwsYuJXPkbyEjpnLscQqIiE0dvZGsLqVn3uziXQ5rsManhhb1TShQ2QcYe04iW+dF81VtA==</InverseQ><D>LnjG4aroh9tgt4NVp/oCq6ZtTFnyTpWhkmP/G7hhLCOimoVdzgnuaZcFjMtavBMcIlnbRGo5ClkP5QGXNo9sDRnWWNk+3bPTcl757lUket3dzQGVz4+rI7mrfgh8SbMWlkdAvpvR0g5KzL4y6jpkXSNH/Xaw7VORZXLEB61xEAE=</D></RSAKeyValue>";
        rsa.FromXmlString(publicPrivateKeyXML);
        //reader.Close();

        return publicPrivateKeyXML;
    }

    public static string descifrar(string textoCifrado)
    {
        inicializarRSA();

        cargarLlavePrivada();

        // Convertir el texto cifrado a su representación en bytse

        byte[] textoCifradoBytes = Convert.FromBase64String(textoCifrado);

        // Realizar el proceso de descifrado

        byte[] textoPlanoBytes = rsa.Decrypt(textoCifradoBytes, false);

        // Convertir el mensaje descifrado a su representación en cadena

        return System.Text.Encoding.UTF8.GetString(textoPlanoBytes);
    }
    //********************************FIN ENCRIPTA RSA*****************************

    //*************************TRIPLE DES DESENCRIPTAR*******************************
    public String Cifrado1(String cadena, String key, String VecI)
    {
        Byte[] plaintext = null;

        plaintext = Convert.FromBase64String(cadena);

        Byte[] keys = System.Text.Encoding.Default.GetBytes(key);
        MemoryStream memdata = new MemoryStream();
        ICryptoTransform transforma = null;

        TripleDESCryptoServiceProvider des3 = new TripleDESCryptoServiceProvider();
        des3.Mode = CipherMode.CBC;

        transforma = des3.CreateDecryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));

        CryptoStream encstream = new CryptoStream(memdata, transforma, CryptoStreamMode.Write);
        encstream.Write(plaintext, 0, plaintext.Length);

        encstream.FlushFinalBlock();
        encstream.Close();

        cadena = System.Text.Encoding.Default.GetString(memdata.ToArray());


        return cadena;
    }
    //*************************FIN TRIPLE DES DESENCRIPTAR*******************************

    public String Cifrado(Byte modo, Byte Algoritmo, String cadena, String key, String VecI)
    {
        Byte[] plaintext = null;

        if (modo == 1)
            plaintext = System.Text.Encoding.Default.GetBytes(cadena);
        else if (modo == 2)
            plaintext = Convert.FromBase64String(cadena);


        Byte[] keys = System.Text.Encoding.Default.GetBytes(key);
        MemoryStream memdata = new MemoryStream();
        ICryptoTransform transforma = null;

        switch (Algoritmo)
        {
            case 1:
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                des.Mode = CipherMode.CBC;
                if (modo == 1)
                    transforma = des.CreateEncryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));
                else if (modo == 2)
                    transforma = des.CreateDecryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));

                break;

            case 2:
                TripleDESCryptoServiceProvider des3 = new TripleDESCryptoServiceProvider();
                des3.Mode = CipherMode.CBC;
                if (modo == 1)
                    transforma = des3.CreateEncryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));
                else if (modo == 2)
                    transforma = des3.CreateDecryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));


                break;

            case 3:
                RC2CryptoServiceProvider rc2 = new RC2CryptoServiceProvider();
                rc2.Mode = CipherMode.CBC;
                if (modo == 1)
                    transforma = rc2.CreateEncryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));
                else if (modo == 2)
                    transforma = rc2.CreateDecryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));

                break;

            case 4:
                RijndaelManaged rj = new RijndaelManaged();
                rj.Mode = CipherMode.CBC;
                if (modo == 1)
                    transforma = rj.CreateEncryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));
                else if (modo == 2)
                    transforma = rj.CreateDecryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));

                break;

            case 5:
                AesManaged aes = new AesManaged();
                aes.Mode = CipherMode.CBC;

                if (modo == 1)
                    transforma = aes.CreateEncryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));
                else if (modo == 2)
                    transforma = aes.CreateDecryptor(keys, System.Text.Encoding.Default.GetBytes(VecI));

                break;




        }


        CryptoStream encstream = new CryptoStream(memdata, transforma, CryptoStreamMode.Write);
        encstream.Write(plaintext, 0, plaintext.Length);

        encstream.FlushFinalBlock();
        encstream.Close();
        if (modo == 1)
            cadena = Convert.ToBase64String(memdata.ToArray());
        else if (modo == 2)
            cadena = System.Text.Encoding.Default.GetString(memdata.ToArray());


        return cadena;


    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Label1.Text = null;
        try
        {
            TextBox1.Text = TextBox1.Text.Replace(@"\", "");
            string decrypted = descifrar(TextBox1.Text);
            Label2.Text = decrypted;

            TextBox2.Text = TextBox2.Text.Replace(@"\", "");
            string decrypted1 = descifrar(TextBox2.Text);
            Label3.Text = decrypted1;

        }
        catch (Exception ex)
        {
            Label1.Text = "" + ex;
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        Label5.Text = null;
        try
        {
            Byte n = 2;
            Byte al = 2;
            TextBox3.Text = TextBox3.Text.Replace(@"\","");
            Label4.Text = Cifrado1(TextBox3.Text, TextBox4.Text, TextBox5.Text);
            Label4.Text = Label4.Text.Replace(""+'"'+"", "");
            Label4.Text = Label4.Text.Replace("{", "");
            Label4.Text = Label4.Text.Replace("}", "");

            string[] UsuarioClave = new string[5];

            char[] delimiterChars = { ':' , ',' , '{' , '}' , '"' , '"'};
            string[] words = Label4.Text.Split(delimiterChars);

            Label5.Text = words[1];
            Label6.Text = words[3];

            /*foreach (string s in words)
            {
                Label5.Text += "<br>" + s;
            }
            for (int i = 0; i < words.Length; i++)
            {
                UsuarioClave[i] = words[i];
            }*/
        }
        catch (Exception ex)
        {
            Label1.Text = "" + ex;
        }
    }
}