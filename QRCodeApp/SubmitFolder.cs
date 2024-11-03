using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace QRCodeApp
{
    internal class SubmitFolder
    {
        public string FolderName { get; set; }
        public string FolderDescription { get; set; }
        public string Password { get; set; }
        public string SoldierId { get; set; }

        public SubmitFolder(string folderName, string folderDescription, string password, string soldierId)
        {
            FolderName = folderName;
            FolderDescription = folderDescription;
            Password = password;
            SoldierId = soldierId;
        }
        public bool checkPassword()
        {
            string hashedPassword = CreateMD5(Password);

            if (hashedPassword == "58ab95098c5bacb1b1c6568722f4cff9") { return true; }
            return false;
        }

        private static string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes); // .NET 5 +
            }
        }
        public SubmitFolder()
        {
        }
    }
}
