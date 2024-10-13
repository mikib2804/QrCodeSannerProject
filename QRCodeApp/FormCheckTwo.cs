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
namespace MyWinFormsApp
{
    public partial class FormCheckTwo : Form
    {
        public FormCheckTwo()
        {
            InitializeComponent();
            //loadImagesButton.Click += (s, e) => LoadImages();//dont work

        }
        private string[] FolderFilesList;
        private FlowLayoutPanel mainGridPanel;
        private Label titleLabel;
        private Label dropFilesLabel;
        private Button selectFolderButton;
        private Label ShowImageUpload;
        private Panel folderSelectPanel;


        private void folderDisplay(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.InitialDirectory = "C:\\Users";
            dialog.IsFolderPicker = true;
            dialog.RestoreDirectory = true;
            dialog.AllowNonFileSystemItems=true; //to show zip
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
            this.Size = new System.Drawing.Size(1430, 700);
            
        }
        private void CreateComponents(string[] items)
        {
            // Clear previous components
            this.flowLayoutPanel.Controls.Clear();
            // Loop through each item and create a label for each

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
                BackColor = Color.LightGray,         // Background color
                ForeColor = Color.Black,         // Text color
                Cursor = Cursors.Hand,             // Set cursor to pointer (hand) on hover
                TextAlign = ContentAlignment.MiddleCenter, // Center the text
                Padding = new Padding(10),
                Text = "File Data Content",
                AutoSize = true,
                Margin = new Padding(5),
                Anchor = AnchorStyles.None, // This allows it to move freely within the panel
            };
            //FlowLayoutPanel selectGridPanel = new FlowLayoutPanel
            //{
            //    AutoScroll = true,
            //    Location = new Point(184, 0),
            //    Name = "flowLayoutPanelInner",
            //    Size = new Size(1000, 600),
            //    TabIndex = 2,
            //    FlowDirection = FlowDirection.TopDown,
            //    //BackColor = Color.Green,
            //};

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
            folderSelectPanel.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(folderSelectPanel.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(folderSelectPanel.Width - radius, folderSelectPanel.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, folderSelectPanel.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                folderSelectPanel.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; // Smooth the drawing
            };
            //folderSelectPanel.Left = (mainGridPanel.Width - folderSelectPanel.Width) / 2; // Manually set horizontal center position
            folderSelectPanel.Paint += panel1_Paint; // Attach Paint event handler

            // Create button1
            ShowImageUpload = new Label
            {
                BackgroundImage = QRCodeApp.Properties.Resources.upload, // Set the background image for button1
                //FlatAppearance = { BorderSize = 0 }, // Remove button border
                FlatStyle = FlatStyle.Flat, // Set button style to flat
                Location = new Point(181, 29), // Set button location
                Name = "button1", // Name of the button
                Size = new Size(132, 124), // Set button size
                TabIndex = 0, // Set tab order
                //UseVisualStyleBackColor = true // Use default visual styles for the button
            };


            // Create selectFolderButton
            selectFolderButton = new Button
            {
                Cursor = Cursors.Hand,
                BackColor = Color.RoyalBlue, // Set button background color to Royal Blue
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), // Set button font and style
                ForeColor = Color.Transparent, // Set button text color
                Location = new Point(135, 171), // Set button location
                Name = "selectFolderButton", // Name of the button
                Size = new Size(225, 50), // Set button size
                TabIndex = 1, // Set tab order
                Text = "Select", // Set button text
                UseVisualStyleBackColor = false // Disable default visual styles (since custom background is set)

            };


            // Create dropFilesLabel
            dropFilesLabel = new Label
            {
                AutoSize = true, // Allow the label to adjust size to fit content
                BackColor = Color.White, // Set background color to white
                Font = new Font("Segoe UI", 12F), // Set label font and style
                Location = new Point(168, 224), // Set label location
                Name = "dropFilesLabel", // Name of the label
                ForeColor = Color.Blue,
                Size = new Size(197, 28), // Set label size
                TabIndex = 2, // Set tab order
                Text = "OR DROP FOLDER HERE" // Set label text
            };

            // Add controls to folderSelectPanel
            folderSelectPanel.Controls.Add(dropFilesLabel);
            folderSelectPanel.Controls.Add(selectFolderButton);
            folderSelectPanel.Controls.Add(ShowImageUpload);

            flowLayoutPanel.Controls.Add(mainGridPanel);
            mainGridPanel.Controls.Add(folderSelectPanel);

            //mainGridPanel.Controls.Add(selectGridPanel);
            //int counter = 400;
            //foreach (var item in items)
            //{
            //    counter += 400;
            //    Label label = new Label
            //    {
            //        BackColor = Color.LightGray,         // Background color
            //        ForeColor = Color.Black,         // Text color
            //        Cursor = Cursors.Hand,             // Set cursor to pointer (hand) on hover
            //        TextAlign = ContentAlignment.MiddleCenter, // Center the text
            //        Padding = new Padding(10),
            //        Text = item,
            //        AutoSize = true,
            //        Margin = new Padding(5),
            //        Anchor = AnchorStyles.None, // This allows it to move freely within the panel
            //    };
            //    label.Click += Label_Click;
            //    // label.Click += (s, e) => { MessageBox.Show($"You clicked: {item}"); };
            //    label.Cursor = Cursors.Hand;
            //    //.Point(x,y)
            //    //label.Location = new System.Drawing.Point(300, counter * 2);
            //    //newPanel.Controls.Add(label); //commented the sow of files 
            //}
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
            // flowLayoutPanel.Controls.Clear();//fix it
            GetListOfFiles FunctionFileObject = new GetListOfFiles("C:/misha/code_Scanner/QRCodeApp/obj");
            FolderFilesList = FunctionFileObject.GetFilesFromFolder();
            Console.WriteLine("folder read worked");
            foreach (var file in FolderFilesList)
            {
                Console.WriteLine(file);
            }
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
            string message="";
            foreach (string directory in directories)
            {
                message += directory + "\n";

            }
            MessageBox.Show($"You clicked:\n {message}");
            //tomorrow do add folders and display here
        }
        private void ShowTheQrList(object sender, EventArgs e)
        {
            FormMakeImgDisplay formMakeImgDisplay = new FormMakeImgDisplay();
            this.flowLayoutPanel.Controls.Clear();
            this.contentPanel.Controls.Clear();
            flowLayoutPanel.FlowDirection = FlowDirection.LeftToRight;
            FlowLayoutPanel newQrPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Location = new Point(184, 0),
                Name = "flowLayoutPanelInner",
                Size = new Size(1245, 700),
                TabIndex = 2,
                //BackColor = Color.Green,
                //FlowDirection = FlowDirection.TopDown,
            };
            flowLayoutPanel.Controls.Add(newQrPanel);

            formMakeImgDisplay.LoadImages(newQrPanel, this.contentPanel);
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

        private void btnQrToText_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
