

using QRCodeApp.Properties;
using System.Windows.Forms;

namespace MyWinFormsApp
{

    public partial class FormMakeImgDisplay 
    {
        public System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCheckTwo));
        private FlowLayoutPanel flowLayoutPanel;
        private Panel contentPanel;
        private string folderSelectedName;
        private string baseFolderName;
        public FormMakeImgDisplay(FlowLayoutPanel flowLayoutPanel, Panel contentPanel)
        {
            this.flowLayoutPanel = flowLayoutPanel;
            this.contentPanel = contentPanel;
        }
        public delegate void ImageDisplayDelegate(object sender, EventArgs e, string folderSelectedName);
        private void DisplayImages(string[] QRedFolders,Image useImage, ImageDisplayDelegate displayFunc)
        {
            foreach (var folderEdited in QRedFolders)
            {
                Panel localPanel = new Panel
                {
                    Width = 200,   
                    Height = 240, 
                    Margin = new Padding(15) 
                };

                PictureBox pictureBox = new PictureBox
                {
                    Image = useImage,
                    SizeMode = PictureBoxSizeMode.StretchImage, 
                    Width = 200, 
                    Height = 200, 
                    Cursor = Cursors.Hand,
                };
               
                pictureBox.Click += (sender, e) => {
                    if (displayFunc.Method.Name.Equals(nameof(SowFileImages)))
                    {
                        this.folderSelectedName=folderEdited;

                    }
                    else if (displayFunc.Method.Name.Equals(nameof(LoadQRImages)))
                    {
                        this.baseFolderName = folderEdited;
                    }
                    displayFunc(sender, e, folderEdited); };
            
                Label titleLabel = new Label
                {
                    Text = Path.GetFileName(folderEdited), // Set the text as the image file name
                    TextAlign = ContentAlignment.MiddleCenter, // Center the text
                    Dock = DockStyle.Bottom, // Dock the label to the bottom of the panel
                    Font = new Font("Arial", 10, FontStyle.Regular), // Set font and size
                    Height = 30, // Set the height of the label
                    ForeColor = Color.Black // Set the font color
                };
                localPanel.Controls.Add(pictureBox);
                localPanel.Controls.Add(titleLabel);
                flowLayoutPanel.Controls.Add(localPanel);
            }
        }
        // function to show the Folders icons
        public void SowFoldersImages()
        {
            

            contentPanel.Controls.Clear();
            string baseUrlConcat = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string relativeDirectory = Path.Combine(baseUrlConcat, "testQr");
            //string imageFolderPath = @"../../testQr/";//switch path to normal path
            if (!Directory.Exists(relativeDirectory))
            {
                Directory.CreateDirectory(relativeDirectory);
                Console.WriteLine($"Created directory: {relativeDirectory}");
            }
            if (Directory.Exists(relativeDirectory))
            {
                string[] QRedFolders = Directory.GetDirectories(relativeDirectory);
                DisplayImages(QRedFolders, (Image)Resources.ImageFolderBlueQr, SowFileImages);
            }
            else
            {
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // function to show the File icons
        public void SowFileImages(object sender, EventArgs e,string folderSelectedName)
        {

            contentPanel.Controls.Clear();
            flowLayoutPanel.Controls.Clear();
            string baseUrlConcat = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string relativeDirectory = Path.Combine(baseUrlConcat, "testQr");
            relativeDirectory = Path.Combine(relativeDirectory, folderSelectedName);
            if (Directory.Exists(relativeDirectory))
            {
               
                string[] QRedFolders = Directory.GetDirectories(relativeDirectory);

                DisplayImages(QRedFolders, (Image)Resources.documentIcon, LoadQRImages);
            }
            else
            {
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadQRImages(object sender, EventArgs e,string folderPath)
        {
            contentPanel.Controls.Clear();
            flowLayoutPanel.Controls.Clear();
            if (Directory.Exists(folderPath))
            {
                string[] imageFiles = Directory.GetFiles(folderPath, "*.png")
                                       .Concat(Directory.GetFiles(folderPath, "*.jpg"))
                                       .ToArray();

                foreach (var imageFile in imageFiles)
                {
                    Panel localPanel = new Panel
                    {
                        Width = 400,   
                        Height = 440,  
                        Margin = new Padding(5) 
                    };
                    PictureBox pictureBox = new PictureBox
                    {
                        Image = Image.FromFile(imageFile),
                        SizeMode = PictureBoxSizeMode.StretchImage, 
                        Width = 400, 
                        Height = 400, 
                        Dock = DockStyle.Top // Dock the image to the top of the panel
                    };

                    Label titleLabel = new Label
                    {
                        Text = Path.GetFileName(imageFile), 
                        TextAlign = ContentAlignment.MiddleCenter, 
                        Dock = DockStyle.Bottom, 
                        Font = new Font("Arial", 10, FontStyle.Regular), 
                        Height = 30, 
                        
                        ForeColor = Color.Black 
                    };

                    localPanel.Controls.Add(pictureBox);
                    localPanel.Controls.Add(titleLabel);
                    flowLayoutPanel.Controls.Add(localPanel);
                }
                PictureBox stylishButton = new PictureBox
                {
                    Image= (Image)Resources.returnfile,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold), // Custom font and bold
                    BackColor = Color.Transparent, // Background color
                    Width = 40, // Button width
                    Height = 40, // Button height
                    Location = new Point(150, 150), // Position in the form
                    Cursor = Cursors.Hand // Change cursor to hand on hover
                };
                stylishButton.Click += (sender, e) => SowFileImages(sender, e,this.folderSelectedName);
                flowLayoutPanel.Controls.Add(stylishButton);
            }
            else
            {
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}