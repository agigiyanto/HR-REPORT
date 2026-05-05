using System.Security.Cryptography;
using System.Text;

namespace HRReportServer.Commons.Helpers;

public static class PasswordHelper
{
    public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] storedSalt)
    {
        using (var hmac = new HMACSHA512())
        {
            hmac.Key = storedSalt;
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != passwordHash[i])
                    return false;
            }
        }

        return true;
    }

    public static byte[] PasswordHash(string password, byte[] passwordSalt)
    {
        using (var hmac = new HMACSHA512())
        {
            hmac.Key = passwordSalt;
            return hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }

    public static byte[] PasswordSalt(string userName)
    {
        byte[] inputBytes = Encoding.UTF8.GetBytes(userName);

        using (var hmac = new HMACSHA512())
        {
            return hmac.ComputeHash(inputBytes);
        }
    }

    public static string PasswordEncryption(string password = "", string key = "")
    {
        string retVal = "";
        string encryptionKey = key;
        byte[] clearBytes = Encoding.Unicode.GetBytes(password);

        using (Aes encryptor = Aes.Create())
        {
            var pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6E, 0x20, 0x4D, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);

            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Clear();
                }

                retVal = Convert.ToBase64String(ms.ToArray());
            }
        }

        return retVal;
    }
    
    public static string PasswordDecrypt(string password, string key = "")
    {
        object retVal = null;
        string encryptionKey = key;
        byte[] clearBytes = Convert.FromBase64String(password);

        using (Aes encryptor = Aes.Create())
        {
            var pdb = new Rfc2898DeriveBytes(encryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6E, 0x20, 0x4D, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
            encryptor.Key = pdb.GetBytes(32);
            encryptor.IV = pdb.GetBytes(16);

            using (MemoryStream ms = new MemoryStream())
            {
                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(clearBytes, 0, clearBytes.Length);
                    cs.Close();
                }

                retVal = Encoding.Unicode.GetString(ms.ToArray());
            }
        }
        return Convert.ToString(retVal);
    }
}