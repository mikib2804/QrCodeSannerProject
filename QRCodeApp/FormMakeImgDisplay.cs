

using QRCodeApp;
using QRCodeApp.Properties;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyWinFormsApp
{

    public partial class FormMakeImgDisplay 
    {
        public System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        private FlowLayoutPanel flowLayoutPanel;
        private Panel contentPanel;
        private Panel localPanel;
        private string folderSelectedName;
        private string baseFolderName;
        private FlowLayoutPanel navPanel;
        private System.Windows.Forms.ComboBox customComboBox;
        Logger logger=new Logger();
        public FormMakeImgDisplay(FlowLayoutPanel flowLayoutPanel, Panel contentPanel,string folderSelectedName="empty")
        {
            this.folderSelectedName = folderSelectedName;
            this.flowLayoutPanel = flowLayoutPanel;
            this.contentPanel = contentPanel;
        }

        public delegate void ImageDisplayDelegate(object sender, EventArgs e, string folderSelectedName);
        private void DisplayImages(string[] QRedFolders,Image useImage, ImageDisplayDelegate displayFunc)
        {
            
            foreach (var folderEdited in QRedFolders)
            {
               localPanel = new Panel
                {
                    Width = 200,   
                    Height = 240, 
                    Margin = new Padding(15) 
                };
                localPanel.SendToBack();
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
                        this.folderSelectedName = folderEdited;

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

             navPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Location = new Point(180, 100),
                Name = "flowLayoutPanelInner",
                Size = new Size(1200, 49),
                //TabIndex = 2,
                BackColor = Color.Transparent,
                 FlowDirection = FlowDirection.RightToLeft,

             };
            flowLayoutPanel.Controls.Add(navPanel);

            PictureBox textFilesFolders = new PictureBox
            {
                Cursor = Cursors.Hand,
                Image = QRCodeApp.Properties.Resources.folderEditToSelect,
                //Location = new Point(190, 17),
                Size = new Size(40, 40),
                Name = "folderizeButton",
                SizeMode = PictureBoxSizeMode.StretchImage,
             
                //Margin = new Padding(1140, 0, 0, 0),

            };
            FlowLayoutPanel comboPanel = new FlowLayoutPanel()
            {
                BackColor = Color.Transparent,
                Size = new Size(260, 43), 
                FlowDirection = FlowDirection.RightToLeft,

            };
            
            customComboBox = new System.Windows.Forms.ComboBox()
            {
                ForeColor = Color.Black,
               Visible= false,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Cursor = Cursors.Hand,
            };
            customComboBox.Cursor = Cursors.Hand;
            customComboBox.Items.Add("Qr Folders");
            customComboBox.Items.Add("Text Folders");
            customComboBox.SelectedItem = "Qr Folders"; // Set by item value
            customComboBox.SelectedIndexChanged += CustomComboBox_SelectedIndexChanged;
            comboPanel.Controls.Add(textFilesFolders);
            comboPanel.Controls.Add(customComboBox);
            

            navPanel.Controls.Add(comboPanel);


            textFilesFolders.Click += TextFilesFolders_Click; ;
            ClickAnimation(textFilesFolders);
            //navPanel.Controls.Add(textFilesFolders);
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
                DisplayImages(QRedFolders, (Image)Resources.blueFolderWithQRICon, SowFileImages);
            }
            else
            {
                logger.Log($"The specified folder does not exist.{MessageBoxButtons.OK} \"Error\" {MessageBoxIcon.Error} ");
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (customComboBox.SelectedItem== "Text Folders")
            {
                flowLayoutPanel.Controls.Clear();
              
                ShowTextFolder formMakeImgDisplay = new ShowTextFolder(flowLayoutPanel, contentPanel);
                formMakeImgDisplay.SowFoldersImages();

            }
            else if (customComboBox.SelectedItem== "Qr Folders")
            {
                flowLayoutPanel.Controls.Clear();
                SowFoldersImages();
            }
        }

        private void TextFilesFolders_Click(object? sender, EventArgs e)
        {


            customComboBox.Visible=!customComboBox.Visible;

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
                logger.Log($"The specified folder does not exist.{MessageBoxButtons.OK} \"Error\" {MessageBoxIcon.Error} ");
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
       
        public void ShowAsSlideShow(Control panelObj, string folderPath)
        {
            //contentPanel.Controls.Clear();
            panelObj.Controls.Clear();
            string[] imageFiles = ShowQrArr(folderPath);
            string folderPathWithoutFilePath = Path.GetDirectoryName(folderPath);
            QrSlideShowCommponent myControl = new QrSlideShowCommponent(imageFiles, folderPathWithoutFilePath, flowLayoutPanel, this.contentPanel);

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
            //myControl.Size= new Size(panelObj.Width, panelObj.Height);
            // Set properties if needed
            //myControl.Location = new Point(10, 10); // Set location
            //myControl.Size = new Size(200, 100); // Set size

            // Add it to the form's Controls collection
            panelObj.Controls.Add(myControl);
        }
        public void LoadQRImages(object sender, EventArgs e,string folderPath)
        {
            contentPanel.Controls.Clear();
            flowLayoutPanel.Controls.Clear();
            FlowLayoutPanel DisplayType = new FlowLayoutPanel
            {
                AutoScroll = true,
                Location = new Point(180, 100),
                Name = "flowLayoutPanelInner",
                Size = new Size(flowLayoutPanel.Width-50, 35),
                TabIndex = 2,
                //BackColor = Color.Green,
                BackColor = Color.Transparent,
                //new Padding(left, top, right, bottom)

                FlowDirection = FlowDirection.RightToLeft,
            };

            this.flowLayoutPanel.Controls.Add(DisplayType);
            PictureBox slideshowbtn = new PictureBox
            {
                Image = (Image)Resources._interface,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 30, // Set width
                Height = DisplayType.Height-6, // Set height
                //Location = new Point(500, 570),
                Location = new Point(DisplayType.Width - DisplayType.Width, (DisplayType.Height - DisplayType.Height) / 2),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(10, 4, 0, 0),


            };
            ClickAnimation(slideshowbtn);
            PictureBox listedbtn = new PictureBox
            {
                Image = (Image)Resources.menu,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 30, // Set width
                Height = DisplayType.Height-6, // Set height
                Location = new Point(500, 570),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
            };
            ClickAnimation(listedbtn);
            FlowLayoutPanel DisplayAllQrPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                //Location = new Point(180, 100),
                Name = "flowLayoutPanelInner",
                Size = new Size(flowLayoutPanel.Width - 7, flowLayoutPanel.Height - 60),
                TabIndex = 2,

                BackColor = Color.Transparent,

            };

            slideshowbtn.Click += (s, e) => ShowAsSlideShow(DisplayAllQrPanel, folderPath);

            listedbtn.Click += (s, e) => displayQrListedOrder(folderPath, DisplayAllQrPanel);//this is the function that shows the qrs
            DisplayType.Controls.Add(slideshowbtn);
            DisplayType.Controls.Add(listedbtn);
            flowLayoutPanel.Controls.Add(DisplayAllQrPanel);
            displayQrListedOrder(folderPath, DisplayAllQrPanel);
        }
        private string[] ShowQrArr(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                string[] imageFiles = Directory.GetFiles(folderPath, "*.png")
                                       .Concat(Directory.GetFiles(folderPath, "*.jpg"))
                                       .ToArray();
                return imageFiles;
            }
            else
            {
                logger.Log($"The specified folder does not exist.{MessageBoxButtons.OK} \"Error\" {MessageBoxIcon.Error} ");
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return Array.Empty<string>(); ;
            }
                     
        }
        private void displayQrListedOrder(string folderPath, Control DisplayAllQrPanel)
        {
            DisplayAllQrPanel.Controls.Clear();
            string[] imageFiles = ShowQrArr(folderPath);

                foreach (var imageFile in imageFiles)
                {
                    Panel localPanel = new Panel
                    {
                        Width = 400,
                        Height = 440,
                        //Margin = new Padding(5) 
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
                    DisplayAllQrPanel.Controls.Add(localPanel);
                }
                PictureBox stylishButton = new PictureBox
                {
                    Image = (Image)Resources.returnfile,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold), // Custom font and bold
                    BackColor = Color.Transparent, // Background color
                    Width = 40, // Button width
                    Height = 40, // Button height
                    Location = new Point(150, 150), // Position in the form
                    Cursor = Cursors.Hand // Change cursor to hand on hover
                };
                stylishButton.Click += (sender, e) => SowFileImages(sender, e, this.folderSelectedName);
                DisplayAllQrPanel.Controls.Add(stylishButton);
            
           
        }

    }
}