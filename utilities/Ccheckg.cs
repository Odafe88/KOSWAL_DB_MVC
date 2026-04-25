using System;
using System.Security.Cryptography;
using System.Text;

namespace CITTADB_MVC.utilities
{
    public static class Ccheckg
    {
        private const string seed = "2uoP0C1tH3x2God0";
        private const string seediv = "12o4qXCd012E05r6";

        public static string convert_pass1(string input, int mode, string key, int type = 0)
        {
            try
            {
                if (string.IsNullOrEmpty(input)) return input;

                if (key == "startup")
                {
                    key = "Hex14fem5qCitta1";
                    type = 1;
                }

                if (key == "paaswd")
                {
                    key = "2uoP0C1tH3x2God0";
                    type = 1;
                }

                if (key == "subrd")
                {
                    key = "C1t2aS0bca7Lmoil";
                    type = 1;
                }

                if (string.IsNullOrEmpty(key))
                {
                    key = "Hex14fem5qCitta1";
                    type = 1;
                }

                if (mode == 0)
                {
                    var encrypted = Encrypt(input, key, type);
                    return base_encode(encrypted);
                }
                else // Decrypt
                {
                    return Decrypt(input, key, type);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return input;
            }
        }

        // MVC's Encrypt method
        private static string Encrypt(string message, string key1, int type = 0, string iv2 = "")
        {
            string iva = "12o4qXCd012E05r6";
            byte[] key;

            if (type == 1)
                key = Encoding.UTF8.GetBytes(key1);
            else
                key = Convert.FromBase64String(key1);

            var iv = Encoding.UTF8.GetBytes(iva);

            using var aesAlg = Aes.Create();
            aesAlg.Key = key;
            aesAlg.IV = iv;
            aesAlg.Padding = PaddingMode.PKCS7;

            var encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            using var ms = new MemoryStream();
            using var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(message);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        internal static string Decrypt(string message, string key1, int type = 0, string iv2 = "")
        {
            string iva = "12o4qXCd012E05r6";
            byte[] cipherText = Convert.FromBase64String(base_decode(message));
            byte[] key;

            if (type == 1)
                key = Encoding.UTF8.GetBytes(key1);
            else
                key = Convert.FromBase64String(key1);

            var iv = Encoding.UTF8.GetBytes(iva);

            using var aesAlg = Aes.Create();
            aesAlg.Key = key;
            aesAlg.IV = iv;
            aesAlg.Padding = PaddingMode.PKCS7;

            var decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            using var ms = new MemoryStream(cipherText);
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            string result = null;
            using var sr = new StreamReader(cs);
            {
                try
                {
                    result = sr.ReadToEnd();
                }
                catch (Exception ex)
                {
                    result = "";
                }
            }
            return result;
        }

        // MVC's base_encode - URL-safe Base64
        public static string base_encode(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            string str1 = input;
            str1 = str1.TrimEnd('=').Replace("+", "-").Replace("/", "_");
            return str1;
        }

        // MVC's base_decode - URL-safe Base64
        public static string base_decode(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;

            string str1 = input;
            str1 = str1.Replace("-", "+").Replace("_", "/");
            var d = str1.Length % 4;
            if (d != 0)
            {
                str1 = str1.TrimEnd('=');
                str1 += d % 2 > 0 ? "=" : "==";
            }
            return str1;
        }

        public static string GenerateClientSecret()
        {
            return Guid.NewGuid().ToString("N");
        }

        public static string get_encrytvalue(string pass4, string pkey)
        {
            pkey = pkey + seed;
            pkey = pkey.Substring(0, 16);
            return convert_pass1(pass4, 1, pkey, 1);
        }


        public static string GenerateEncryptionDecryptionKey()
        {
            var randomNumber = new byte[16];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public static string GenerateSecretKey()
        {
            var randomNumber = new byte[16];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        public static string EncryptAES(string plainText, string key)
        {
            if (string.IsNullOrEmpty(plainText)) return plainText;

            try
            {
                key = key.Substring(0, 16);
                var iv = seediv.Substring(0, 16);

                using var aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
                using var ms = new MemoryStream();
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    using var sw = new StreamWriter(cs);
                    sw.Write(plainText);
                }

                return Convert.ToBase64String(ms.ToArray());
            }
            catch
            {
                return plainText;
            }
        }

        public static string DecryptAES(string cipherText, string key)
        {
            if (string.IsNullOrEmpty(cipherText)) return cipherText;

            try
            {
                key = key.Substring(0, 16);
                var iv = seediv.Substring(0, 16);

                using var aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes(key);
                aes.IV = Encoding.UTF8.GetBytes(iv);
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
                using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using var sr = new StreamReader(cs);

                return sr.ReadToEnd();
            }
            catch
            {
                return cipherText;
            }
        }
    }
}