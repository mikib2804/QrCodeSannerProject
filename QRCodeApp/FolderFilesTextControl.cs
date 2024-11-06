using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QRCodeApp
{
    public partial class FolderFilesTextControl : UserControl
    {
        private List<FileDataClass> filesList = new List<FileDataClass>();
        string folderPath;
        string fullNameToDel;
        string clickedName;
        FlowLayoutPanel fileDisplayPanelStam;
        FlowLayoutPanel flowLayoutPanel;
        Panel contentPanel;
        public FolderFilesTextControl(string folderPath, FlowLayoutPanel flowLayoutPanel, Panel contentPanel)
        {
            this.flowLayoutPanel = flowLayoutPanel;
            this.contentPanel = contentPanel;
            this.folderPath= folderPath;
            InitializeComponent();
            roundedCorner(EditPanelAlert);
            roundedCorner(textContantPanel);
            roundedCorner(FileDisplayPanelControl);
            roundedCorner(InnerPanelContant);
            roundedCorner(AlertPanel);
            ClickAnimation(ReturnIcon);
            ClickAnimation(EditIconSave);
            ClickAnimation(closeAlertIcon);
            ClickAnimation(filesIcon);
            FatchFiles();
        }

     
        private  List<FileDataClass> GetFileContentsFromFolder()
        {
            List<FileDataClass> ListFiles = new List<FileDataClass>();

            try
            {
                string[] files = Directory.GetFiles(this.folderPath);
                for (int counter = 0; counter < files.Length; counter++)
                {
                    ListFiles.Add(new FileDataClass(files[counter], counter));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return ListFiles;
        }

        private void FatchFiles()
        {
            FileDisplayPanelControl.Controls.Clear() ;
            filesList = GetFileContentsFromFolder();
            for (int counter = 0; counter < filesList.Count; counter++) {
                FlowLayoutPanel fileDisplayPanel = new System.Windows.Forms.FlowLayoutPanel
                {
                    Size = new System.Drawing.Size(100, 28),
                    BackColor = System.Drawing.Color.LightGray,
                    //BorderStyle = BorderStyle.FixedSingle,
                    BorderStyle = BorderStyle.None,
                    Tag = counter,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(4, 10, 0, 0),

                };
                //roundedCorner(fileDisplayPanel);
                PictureBox removeFile = new PictureBox()
                {
                    Size = new System.Drawing.Size(10, 10),
                    Image = Properties.Resources.close1,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Cursor = Cursors.Hand,

                };
                removeFile.Click += (sender, e) => { RemoveFile_Click(sender, e, filesList[counter-1].FileFullPath); };
                Panel fileBtn = new Panel
                {
                    Text = $"{filesList[counter].FileName}",
                    Size = new System.Drawing.Size(76, 27),
                    ForeColor = System.Drawing.Color.Black,
                    Cursor = Cursors.Hand,

                };
                Label label1 = new Label
                {
                    Text = $"{filesList[counter].FileName}",
                    AutoSize = true,
                    Margin = new Padding(5, 0, 0, 0),

                };
                roundedCorner(fileDisplayPanel);
                fileBtn.Controls.Add(label1);
                fileDisplayPanel.Controls.Add(fileBtn);
                fileDisplayPanel.Controls.Add(removeFile);
                FileDisplayPanelControl.Controls.Add(fileDisplayPanel);

                fileDisplayPanel.Click += (sender, e) =>
                {
                    clickedName = filesList[counter].FileName;
                    int fileId = (int)fileDisplayPanel.Tag; 
                    FileBtn_Click(sender, e, fileId); 
                };
                fileBtn.Click += (sender, e) =>
                {
                    clickedName = filesList[counter-1].FileName;
                    int fileId = (int)fileDisplayPanel.Tag; 
                    FileBtn_Click(sender, e, fileId); 
                };
                label1.Click += (sender, e) =>
                {
                    clickedName = filesList[counter-1].FileName;
                    int fileId = (int)fileDisplayPanel.Tag; 
                    FileBtn_Click(sender, e, fileId); 
                };
                //fileDisplayPanel.Click += (sender, e) => FileBtn_Click(sender, e, (int)fileDisplayPanel.Tag);
                //fileBtn.Click += (sender, e) => FileBtn_Click(sender, e, (int)fileDisplayPanel.Tag);
                //label1.Click += (sender, e) => FileBtn_Click(sender, e, (int)fileDisplayPanel.Tag);
            }
           
        }

        private void RemoveFile_Click(object? sender, EventArgs e,string path)
        {
            this.fullNameToDel = path;
            AlertPanel.Visible= !AlertPanel.Visible;
        }

        private void FileBtn_Click(object? sender, EventArgs e, int indexp)
        {
            if (indexp >= 0 && indexp <= filesList.Count)
            {
                if (indexp - 1 < 0) { richTextBoxFileConatant.Text = filesList[indexp].FileContent; }
                else
                {
                    richTextBoxFileConatant.Text = filesList[indexp].FileContent;
                }
            }
            else
            {
                MessageBox.Show("Invalid index.");
            }
        }
        private void FilesIcon_Click(object sender, EventArgs e)
        {
            FatchFiles();
        }
        private void roundedCorner(Control myControl)
        {
            myControl.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(myControl.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(myControl.Width - radius, myControl.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, myControl.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                myControl.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; // Smooth the drawing
            };
        }
        private void ClickAnimation(Control programLayout)
        {
            Size originalSize = programLayout.Size;
            Point originalLocation = programLayout.Location;
            programLayout.MouseDown += (s, e) =>
            {
                programLayout.Size = new Size((int)(originalSize.Width * 0.9), (int)(originalSize.Height * 0.9));
                programLayout.Location = new Point(originalLocation.X + (originalSize.Width - programLayout.Width) / 2,
                                                originalLocation.Y + (originalSize.Height - programLayout.Height) / 2);
            };
            programLayout.MouseUp += (s, e) =>
            {
                programLayout.Size = originalSize;
                programLayout.Location = originalLocation;
            };
        }
        private void RemoveFile_Click(object? sender, EventArgs e, FlowLayoutPanel textFilesShow, FlowLayoutPanel fileDisplayPanel)
        {
            textFilesShow.Controls.Remove(fileDisplayPanel);
        }
      
        private void YesBtn_Click(object sender, EventArgs e )
        {

            if (File.Exists(fullNameToDel))
            {
                try
                {
                    //RemoveFile_Click(sender,e,FileDisplayPanelControl, fileDisplayPanel);
                    
                    string folderPath = Path.GetDirectoryName(fullNameToDel);
                    File.Delete(fullNameToDel);
                    FatchFiles();
                    string[] files = Directory.GetFiles(folderPath);
                    if (files.Length == 0)
                    {

                        try
                        {
                            Directory.Delete(folderPath);
                            Console.WriteLine("Folder removed successfully.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error removing folder: {ex.Message}");
                        }
                    }
                    AlertPanel.Visible = !AlertPanel.Visible;

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred while deleting the file: {ex.Message}");
                }
            }
        }

        private void NoBtn_Click(object sender, EventArgs e)
        {
            AlertPanel.Visible = !AlertPanel.Visible;

        }
        private void CleanText_Click(object sender, EventArgs e)
        {
            richTextBoxFileConatant.Clear();        }
        private void CloseAlertIcon_Click(object sender, EventArgs e)
        {

            AlertPanel.Visible = !AlertPanel.Visible;
        }
        private  string FindFileInFolder(string folderPath, string fileName)
        {
            string[] files = Directory.GetFiles(folderPath);
            foreach (var file in files)
            {
                string currentFileName = Path.GetFileName(file);
                if (currentFileName.Equals(fileName, StringComparison.OrdinalIgnoreCase))
                {
                    return file;
                }
            }
            return null;
        }
        private void EditIconSave_Click(object sender, EventArgs e)
        {
            string filePath = FindFileInFolder(folderPath, this.clickedName);
            if (richTextBoxFileConatant.Text != ""&& filePath!=null)
            {
                File.WriteAllText(filePath, richTextBoxFileConatant.Text);
                FatchFiles();
            }


        }
        private void ReturnIcon_Click(object sender, EventArgs e)
        {
            ShowTextFolder formMakeImgDisplay = new ShowTextFolder(flowLayoutPanel, contentPanel);
            flowLayoutPanel.Controls.Clear();
            formMakeImgDisplay.SowFoldersImages();
        }


        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void TitelFiles_Click(object sender, EventArgs e)
        {

        }
    }
}
