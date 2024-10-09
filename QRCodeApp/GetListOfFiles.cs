using System;
using System.Windows.Forms;
using System.Drawing;
using System;
using System.IO;

namespace MyWinFormsApp
{
    public partial class GetListOfFiles

    {
        //members
        public GetListOfFiles(string directoryPath)
        {
            this.folderPath = directoryPath;
        }
        public GetListOfFiles()
        {
        }
        public string folderPath { get; set; } // Getter and Setter in one line
        public string GetFileContent(string filePath)
        {
            string fileContents = File.ReadAllText(filePath);
            return fileContents;
        }
        public string[] GetFilesFromFolder()
        {
            string[] files = Directory.GetFiles(this.folderPath);

            // Create a HashSet to store unique file types (extensions)
            HashSet<string> fileTypes = new HashSet<string>();

            // Iterate through the files and collect their extensions
            foreach (var file in files)
            {
                string extension = Path.GetExtension(file);
                if (!string.IsNullOrEmpty(extension))
                {
                    fileTypes.Add(extension);
                }
            }
            return files;

        }
    }


}