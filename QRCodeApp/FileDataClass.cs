using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRCodeApp
{
    internal class FileDataClass
    {
        public string FileName { get; set; }
        public int FileId { get; set; }
        public string FileContent { get; set; }
        public string FileFullPath { get; set; }

        public FileDataClass(string filePath, int id)
        {
            FileName = Path.GetFileName(filePath);
            FileId = id; 
            FileContent = LoadFileContent(filePath);
            FileFullPath = filePath;
        }
        private string LoadFileContent(string filePath)
        {
            try
            {
                return File.ReadAllText(filePath); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error reading file content: {ex.Message}");
                return string.Empty;
            }
        }
    }
}
