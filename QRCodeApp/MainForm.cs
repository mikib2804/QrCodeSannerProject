using System;
using System.Windows.Forms;
using System.Drawing;
using ZXing;
using ZXing.Common;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using QRCoder;
using System.Collections.Generic;
using System.Windows.Forms;
using Padding = System.Windows.Forms.Padding;
using System.Diagnostics.Metrics;
using static MyWinFormsApp.FormMakeImgDisplay;
using QRCodeApp.Properties;
using System.Drawing.Drawing2D;
using QRCodeApp;
using Microsoft.WindowsAPICodePack.Dialogs;
using System.Linq;
namespace MyWinFormsApp
{
    public partial class MainForm : Form
    {
        int counterSlide = 1;
        string[] files = Directory.GetFiles($"..\\..\\..\\Help_Img");
        public MainForm()
        {
            InitializeComponent();
            HelpImgPanelBox.BackgroundImage = Image.FromFile($"..\\..\\..\\Help_Img\\Screenshot_1.png");

            ClickAnimation(nextSlideHelp);
            ClickAnimation(prevSlideHelp);
            ClickAnimation(CloseHelpIcon);
            ClickAnimation(helpInfoBtn);
            roundedCorner(GridViewHelp);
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
        private string[] FolderFilesList;
        private FlowLayoutPanel mainGridPanel;
        private Label titleLabel;
        private Label dropFilesLabel;
        private Button selectFolderButton;
        private Label ShowImageUpload;
        private Panel folderSelectPanel;
        private Panel backgroundPanel;


        private void folderDisplay(object sender, EventArgs e)
        {
            var originalBounds = this.Bounds;
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.InitialDirectory = "C:\\Users";
            dialog.IsFolderPicker = true;
            dialog.RestoreDirectory = true;
            dialog.AllowNonFileSystemItems = true; //to show zip
            //this.WindowState = FormWindowState.Maximized;
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                string selectedFolder = dialog.FileName;

                string[] files = Directory.GetFiles(selectedFolder, "*.*", SearchOption.AllDirectories);
                string message = "Files in the selected folder:\n";
                foreach (string file in files)
                {
                    message += file + "\n";
                }
                this.flowLayoutPanel.Controls.Clear();
                DIsplayFiles dIsplayFiles = new DIsplayFiles(files);
                dIsplayFiles.CreateFilesDisplay(flowLayoutPanel);
                MessageBox.Show(message);
            }
            //this.Size = new System.Drawing.Size(1430, 700);
            // Resume layout and restore original bounds of the app after the folder selection
            this.ResumeLayout();
            this.Bounds = originalBounds;
            this.Refresh();

        }
        private void CreateComponents(string[] items)
        {
            this.flowLayoutPanel.Controls.Clear();

            flowLayoutPanel.FlowDirection = FlowDirection.TopDown;
            mainGridPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Location = new Point(184, 0),
                Name = "flowLayoutPanelInner",
                Size = new Size(1200, 650),
                TabIndex = 2,
                FlowDirection = FlowDirection.TopDown,
                BackColor = Color.Transparent,
            };
            titleLabel = new Label
            {
                BackColor = Color.LightGray,
                ForeColor = Color.Black,
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(10),
                Text = "File Data Content",
                AutoSize = true,
                Margin = new Padding(5),
                Anchor = AnchorStyles.None,
            };

            backgroundPanel = new Panel
            {
                AllowDrop = true,
                BackColor = Color.FromArgb(233, 233, 233),
                ForeColor = Color.Black,
                Location = new Point(3, 3),
                Name = "folderSelectPanel",
                Size = new Size(495, 283),
                TabIndex = 0,
                Margin = new Padding(
               (mainGridPanel.ClientSize.Width - 500) / 2,  // Horizontal center
               (mainGridPanel.ClientSize.Height - 500) / 2, // vertical center
               0,  // Right padding
               10  // Bottom padding
               ),
            };
            roundedCorner(backgroundPanel);
            folderSelectPanel = new Panel
            {
                AllowDrop = true,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Location = new Point(3, 3),
                Name = "folderSelectPanel",
                Size = new Size(489, 277),
                TabIndex = 0,
                Margin = new Padding(
                (mainGridPanel.ClientSize.Width - 500) / 2,  // Horizontal center
                (mainGridPanel.ClientSize.Height - 500) / 2, // vertical center
                0,  // Right padding
                10  // Bottom padding
                ),
            };

            //folderSelectPanel.Paint += (s, e) =>
            //{
            //    int radius = 20;
            //    GraphicsPath path = new GraphicsPath();
            //    path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
            //    path.AddArc(folderSelectPanel.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
            //    path.AddArc(folderSelectPanel.Width - radius, folderSelectPanel.Height - radius, radius, radius, 0, 90); // Bottom-right corner
            //    path.AddArc(0, folderSelectPanel.Height - radius, radius, radius, 90, 90); // Bottom-left corner
            //    path.CloseAllFigures();
            //    folderSelectPanel.Region = new Region(path);
            //    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            //};
            roundedCorner(folderSelectPanel);
            folderSelectPanel.Paint += panel1_Paint;
            ShowImageUpload = new Label
            {
                BackgroundImage = QRCodeApp.Properties.Resources.upload,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(181, 29),
                Name = "button1",
                Size = new Size(132, 124),
                TabIndex = 0,
            };
            selectFolderButton = new Button
            {
                Cursor = Cursors.Hand,
                BackColor = Color.RoyalBlue,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Transparent,
                Location = new Point(135, 171),
                Name = "selectFolderButton",
                Size = new Size(225, 50),
                TabIndex = 1,
                Text = "Select",
                UseVisualStyleBackColor = false

            };

            dropFilesLabel = new Label
            {
                AutoSize = true,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 12F),
                Location = new Point(164, 224),
                Name = "dropFilesLabel",
                //ForeColor = Color.Blue,
                ForeColor = Color.FromArgb(80, 114, 167),
                Size = new Size(197, 28),
                TabIndex = 2,
                Text = "OR DROP FOLDER HERE",
            };
            folderSelectPanel.Controls.Add(dropFilesLabel);
            folderSelectPanel.Controls.Add(selectFolderButton);
            folderSelectPanel.Controls.Add(ShowImageUpload);
            backgroundPanel.Controls.Add(folderSelectPanel);
            flowLayoutPanel.Controls.Add(mainGridPanel);
            mainGridPanel.Controls.Add(backgroundPanel);


        }
        private void roundedCorner(Control control)
        {
            control.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(control.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(control.Width - radius, control.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, control.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                control.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            };
        }
        private void btnQrCreate(object sender, EventArgs e)//unused shit
        {
            string folderPath = "../../testQr/qrImage.jpg";
            lab_label1.Text = "QR code generated successfully!";
            GetQRcode QRcodeobj = new GetQRcode(folderPath, "bla bla");
            QRcodeobj.createQrFromList();
            // .Save("C:/misha/code_Scanner/testQr/zText_QR_Code.jpg");
            Console.WriteLine("QR code generated successfully!");

        }
        private void btnShowFiles(object sender, EventArgs e)
        {
            contentPanel.Controls.Clear();
            CreateComponents(FolderFilesList);
            selectFolderButton.Click += folderDisplay;


        }
        private void showEditedQrFolders(object sender, EventArgs e)
        {
            string baseUrl = AppDomain.CurrentDomain.BaseDirectory;
            GetQRcode objQRcode = new GetQRcode();
            string baseUrlConcat = Path.GetFullPath(Path.Combine(baseUrl, "..", "..", ".."));
            string relativeDirectory = Path.Combine(baseUrlConcat, "testQr");
            objQRcode.checkIfTheFolderExists(relativeDirectory);
            string[] directories = Directory.GetDirectories(relativeDirectory);
            string message = "";
            foreach (string directory in directories)
            {
                message += directory + "\n";

            }
            MessageBox.Show($"You clicked:\n {message}");
            //tomorrow do add folders and display here
            //and add git ignore 
        }
        private void ShowTheQrList(object sender, EventArgs e)
        {

            this.flowLayoutPanel.Controls.Clear();
            this.contentPanel.Controls.Clear();
            flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
            FlowLayoutPanel newQrPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Location = new Point(180, 100),
                Name = "flowLayoutPanelInner",
                Size = new Size(1238, 692),
                TabIndex = 2,
                

            };
            
            //folderizeButton.Click += pictureBox1_Click;
            flowLayoutPanel.Controls.Add(newQrPanel);
            FormMakeImgDisplay formMakeImgDisplay = new FormMakeImgDisplay(newQrPanel, this.contentPanel);
            formMakeImgDisplay.SowFoldersImages();//displays the qr images 
        }

        private void QrFromText_Click(object sender, EventArgs e)
        {
            flowLayoutPanel.Controls.Clear();
            FlowLayoutPanel TextBoxViewPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Location = new Point(184, 0),
                Name = "flowLayoutPanelInner",
                Size = new Size(1200, 670),
                TabIndex = 2,
                BackColor = Color.LightSlateGray,
                FlowDirection = FlowDirection.TopDown,
            };
            flowLayoutPanel.Controls.Add(TextBoxViewPanel);
            TextToQrGen textToQrGen = new TextToQrGen();
            textToQrGen.CreateFilesDisplay(TextBoxViewPanel);
        }
        private void PrevSlideHelp_Click(object sender, EventArgs e)
        {
            if (counterSlide > 1 )
            {
                counterSlide -= 1;
                HelpImgPanelBox.BackgroundImage = Image.FromFile($"..\\..\\..\\Help_Img\\Screenshot_{counterSlide}.png");
                
            }
        }

        private void NextSlideHelp_Click(object sender, EventArgs e)
        {
            if (counterSlide < files.Length)
            {
                counterSlide += 1;
                HelpImgPanelBox.BackgroundImage = Image.FromFile($"..\\..\\..\\Help_Img\\Screenshot_{counterSlide}.png");
                

            }
            
        }
        private void CloseHelpIcon_Click(object sender, EventArgs e)
        {
            GridViewHelp.Visible = !GridViewHelp.Visible;
        }
        private void HelpInfoBtn_Click(object sender, EventArgs e)
        {
            GridViewHelp.Visible = !GridViewHelp.Visible;
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnOption1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void contentPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormCheckTwo_Load(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void displayProgramImg_Click(object sender, EventArgs e)
        {

        }



        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ScanLayOut_Click(object sender, EventArgs e)
        {
            // makes the click animation
           
            flowLayoutPanel.Controls.Clear();
            QrRecognitionView qrRecognitionView = new QrRecognitionView(flowLayoutPanel);
            flowLayoutPanel.Controls.Add(qrRecognitionView);
        }
    }
}
