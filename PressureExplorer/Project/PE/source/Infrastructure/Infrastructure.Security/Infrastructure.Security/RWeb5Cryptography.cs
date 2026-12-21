using System.Text;

namespace RWeb.Infrastructure.Security.RWeb6Security
{
    /// <summary>
    /// RWeb 5.11.x cryptography library - based on Rob Francis works.
    /// </summary>
    public class RWeb5Cryptography
    {
        public static string Encrypt(string value)
        {
            return EncryptDecryptSameSize(value);
        }

        public static string Decrypt(string value)
        {
            return EncryptDecryptSameSize(value);
        }

        /// <summary>
        /// Calculate checksum for a string.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static int CalculateChecksum(string value)
        {
            UnicodeEncoding encoding = new UnicodeEncoding();
            byte[] valueInBytes = encoding.GetBytes(value);
            int checksum = 0;
            for (int i = 0; i < valueInBytes.Length; i++)
            {
                checksum += valueInBytes[i];
            }
            return checksum;
        }

        /// <summary>
        /// Compute exclusive or with 237 for each byte in the string.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        private static string EncryptDecryptSameSize(string value)
        {
            const byte XorOperand = 237;

            if (value == null)
            {
                return null;
            }

            // Convert string to an array of byte
            UnicodeEncoding encoding = new UnicodeEncoding();
            byte[] bytesBefore = encoding.GetBytes(value);
            byte[] bytesAfter = new byte[bytesBefore.Length];

            // Encrypt/decrypt each element of array and put it in another array
            for (int i = 0; i < bytesBefore.Length; i++)
            {
                bytesAfter[i] = (byte)(bytesBefore[i] ^ XorOperand);
            }

            // Return encrypted/decrypted string
            return encoding.GetString(bytesAfter);
        }
    }
}
