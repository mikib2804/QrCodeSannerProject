using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace QRCodeApp
{
    internal class SubmitFolder
    {
        public string FolderName { get; set; }
        public string FolderDescription { get; set; }
        public string Password { get; set; }
        public List<string> FilesContantArr { get; set; }
        public List<string> fileNamesArr { get; set; }
        Logger logger=new Logger(); 

        public SubmitFolder(string folderName, string folderDescription, string password, List<string> filesContant, List<string> fileNamesArr)
        {
            FolderName = folderName;
            FolderDescription = folderDescription;
            Password = password;
            FilesContantArr = filesContant;
            this.fileNamesArr = fileNamesArr;
        }
        private bool checkPassword()
        {
            string hashedPassword = CreateMD5(Password);

            if (string.Equals(hashedPassword, "58ab95098c5bacb1b1c6568722f4cff9", StringComparison.OrdinalIgnoreCase)) { return true; }
            return false;
        }
        private bool checkFolderName()
        {

            if (this.FolderName.Length==0|| this.FolderName.Length>10) { return false; }
            return true;
        }
        private void checkIfTheFolderExists(string folder)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                logger.Log($"Created directory: {folder}");
                Console.WriteLine($"Created directory: {folder}");
            }
        }
        public bool CheckAndSaveNewFolder()
        {
            if (!checkPassword() || !checkFolderName())
            {
                return false;
                

            }
            SaveFolder();
            return true;    
        }
        private void SaveFolder()
        {
            string baseUrl = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo dirInfo = Directory.GetParent(baseUrl);
            string lastFolderName = dirInfo.Name;//get the selected folder name

            string baseUrlConcat = Path.GetFullPath(Path.Combine(baseUrl, "..", "..", ".."));
            string relativeDirectory = Path.Combine(baseUrlConcat, "TextFolderQr");
            checkIfTheFolderExists(relativeDirectory);
            relativeDirectory = Path.Combine(relativeDirectory, this.FolderName);
            checkIfTheFolderExists(relativeDirectory);
            for (int i = 0; i < this.FilesContantArr.Count; i++) {
                saveTextFile(relativeDirectory, fileNamesArr[i], FilesContantArr[i]);
            }
        }
        private bool saveTextFile(string textPath, string filName, string textContant)
        {
            try
            {
                string txtPath = Path.Combine(textPath, filName);

                StreamWriter sw = new StreamWriter($"{txtPath}.txt");
                sw.WriteLine(textContant);
                sw.Close();
                return true;
            }
            catch (Exception e)
            {
                logger.Log($"Exception{e}");
                return false;
            }
        }
        private static string CreateMD5(string input)
        {
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                return Convert.ToHexString(hashBytes);
            }
        }
        public SubmitFolder()
        {
        }
    }
}
