using MyWinFormsApp;
using QRCodeApp.Properties;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QRCodeApp
{
    internal class ShowTextFolder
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
        public ShowTextFolder(FlowLayoutPanel flowLayoutPanel, Panel contentPanel, string folderSelectedName = "empty")
        {
            this.folderSelectedName = folderSelectedName;
            this.flowLayoutPanel = flowLayoutPanel;
            this.contentPanel = contentPanel;
        }

        public delegate void ImageDisplayDelegate(object sender, EventArgs e, string folderSelectedName);
        private void DisplayImages(string[] textFolders, Image useImage, ImageDisplayDelegate? displayFunc)
        {

            foreach (var folderEdited in textFolders)
            {
                string[] files = Directory.GetFiles(folderEdited);
                if (files.Length != 0 )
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
                        else if (displayFunc.Method.Name.Equals(nameof(LoadTextEditor)))
                        {
                            this.baseFolderName = folderEdited;
                        }
                        displayFunc(sender, e, folderEdited);
                    };

                    Label titleLabel = new Label
                    {
                        Text = Path.GetFileName(folderEdited), 
                        TextAlign = ContentAlignment.MiddleCenter, 
                        Dock = DockStyle.Bottom, 
                        Font = new Font("Arial", 10, FontStyle.Regular), 
                        Height = 30,
                        ForeColor = Color.Black ,
                    };
                    localPanel.Controls.Add(pictureBox);
                    localPanel.Controls.Add(titleLabel);
                    flowLayoutPanel.Controls.Add(localPanel);
                
            }
                

            }
        }
        private void CustomComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (customComboBox.SelectedItem == "Qr Folders")
            {
                flowLayoutPanel.Controls.Clear();

                FormMakeImgDisplay formMakeImgDisplay = new FormMakeImgDisplay(flowLayoutPanel, contentPanel);
                formMakeImgDisplay.SowFoldersImages();

            }
            else if (customComboBox.SelectedItem == "Text Folders")
            {
                flowLayoutPanel.Controls.Clear();
                SowFoldersImages();
            }
        }
        private void TextFilesFolders_Click(object? sender, EventArgs e)
        {


            customComboBox.Visible = !customComboBox.Visible;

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
                Image = QRCodeApp.Properties.Resources.blueFolderWithCloringpng,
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
                Visible = false,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Cursor = Cursors.Hand,

            };

            customComboBox.Items.Add("Qr Folders");
            customComboBox.Items.Add("Text Folders");
            customComboBox.SelectedItem = "Text Folders"; // Set by item value
            customComboBox.SelectedIndexChanged += CustomComboBox_SelectedIndexChanged;
            comboPanel.Controls.Add(textFilesFolders);
            comboPanel.Controls.Add(customComboBox);


            navPanel.Controls.Add(comboPanel);


            textFilesFolders.Click += TextFilesFolders_Click; ;
            ClickAnimation(textFilesFolders);
            //navPanel.Controls.Add(textFilesFolders);
            contentPanel.Controls.Clear();
            string baseUrlConcat = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string relativeDirectory = Path.Combine(baseUrlConcat, "TextFolderQr");
            //string imageFolderPath = @"../../testQr/";//switch path to normal path
            if (!Directory.Exists(relativeDirectory))
            {
                Directory.CreateDirectory(relativeDirectory);
                Console.WriteLine($"Created directory: {relativeDirectory}");
            }
            if (Directory.Exists(relativeDirectory))
            {
                string[] QRedFolders = Directory.GetDirectories(relativeDirectory);
                DisplayImages(QRedFolders, (Image)Resources.folderEditToSelectTxtTitel, SowFileImages);
            }
            else
            {
                logger.Log( $"The specified folder does not exist.{MessageBoxButtons.OK} \"Error\" {MessageBoxIcon.Error} ");
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        public void SowFileImages(object sender, EventArgs e, string folderSelectedName)
        {

            contentPanel.Controls.Clear();
            flowLayoutPanel.Controls.Clear();
            string baseUrlConcat = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
            string relativeDirectory = Path.Combine(baseUrlConcat, "TextFolderQr");
            relativeDirectory = Path.Combine(relativeDirectory, folderSelectedName);
            if (Directory.Exists(relativeDirectory))
            {

                //string[] textFolders = Directory.GetDirectories(relativeDirectory);
                LoadTextEditor(relativeDirectory);
                //DisplayImages(textFolders, (Image)Resources.documentIcon, LoadTextEditor);
            }
            else
            {
                logger.Log($"The specified folder does not exist.{MessageBoxButtons.OK} \"Error\" {MessageBoxIcon.Error} ");
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadTextEditor(string relativeDirectory)//object sender, EventArgs e, string folderSelectedName
        {
            FolderFilesTextControl folderFilesTextControl = new FolderFilesTextControl(relativeDirectory, flowLayoutPanel, contentPanel);
            flowLayoutPanel.Controls.Add(folderFilesTextControl);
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

    }
}
