using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace common
{
    public static class AESHelper
    {
        /// <summary>
        /// AES-256 加密（兼容任意长度密码）
        /// </summary>
        /// 

        public static string AESEncrypt(string data, string password)
        {
            byte[] salt = Encoding.UTF8.GetBytes("JyPassword");
            var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000); // .NET 3.5 无 Dispose()
            byte[] key = pbkdf2.GetBytes(32); // AES-256 需要 32 字节 Key
            byte[] iv = pbkdf2.GetBytes(16);  // AES 需要 16 字节 IV

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        byte[] dataBytes = Encoding.UTF8.GetBytes(data);
                        cs.Write(dataBytes, 0, dataBytes.Length);
                        cs.FlushFinalBlock();
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// AES-256 解密（兼容任意长度密码）
        /// </summary>
        public static string AESDecrypt(string encryptedData, string password)
        {
            try
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedData);
                byte[] salt = Encoding.UTF8.GetBytes("JyPassword");
                var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 10000); // .NET 3.5 无 Dispose()
                byte[] key = pbkdf2.GetBytes(32);
                byte[] iv = pbkdf2.GetBytes(16);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (MemoryStream ms = new MemoryStream(encryptedBytes))
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read))
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
            catch
            {
                return null; // 解密失败（密码错误或数据损坏）
            }
        }
    }
}
