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

namespace MyWinFormsApp
{
    public partial class FormCheckTwo : Form
    {
        public FormCheckTwo()
        {
            InitializeComponent();
            //loadImagesButton.Click += (s, e) => LoadImages();//dont work

        }

        // private void BtnOption1_Click(object sender, EventArgs e)
        // {
        //     contentPanel.Controls.Clear();
        //     Label label = new Label();
        //     label.Text = "This is Option 1 screen";
        //     label.Font = new System.Drawing.Font("Arial", 20);
        //     label.Dock = DockStyle.Fill;
        //     label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //     contentPanel.Controls.Add(label);
        // }

        // private void BtnOption2_Click(object sender, EventArgs e)
        // {
        //     contentPanel.Controls.Clear();
        //     Label label = new Label();
        //     label.Text = "This is Option 2 screen";
        //     label.Font = new System.Drawing.Font("Arial", 20);
        //     label.Dock = DockStyle.Fill;
        //     label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //     contentPanel.Controls.Add(label);
        // }
        private void CreateComponents(string[] items)
        {
            // Clear previous components
            this.flowLayoutPanel.Controls.Clear();
            // Loop through each item and create a label for each
            int counter = 0;
            foreach (var item in items)
            {
                counter++;
                Label label = new Label
                {
                    BackColor = Color.LightGray,         // Background color
                    ForeColor = Color.Black,         // Text color
                    Cursor = Cursors.Hand,             // Set cursor to pointer (hand) on hover
                    TextAlign = ContentAlignment.MiddleCenter, // Center the text
                    Padding = new Padding(10),
                    Text = item,
                    AutoSize = true,
                    Margin = new Padding(5)
                };
                label.Click += Label_Click;
                // label.Click += (s, e) => { MessageBox.Show($"You clicked: {item}"); };
                label.Cursor = Cursors.Hand;
                //.Point(x,y)
                label.Location = new System.Drawing.Point(300, counter * 60);
                this.flowLayoutPanel.Controls.Add(label);
            }
        }
        private void Label_Click(object? sender, EventArgs e)
        {
            if (sender is Label clickedLabel)
            {

                string labelData = clickedLabel.Text;
                GetListOfFiles getListOfFiles = new GetListOfFiles();
                string fileContent = getListOfFiles.GetFileContent(labelData);
                string nameOfClickedFile = Path.GetFileName(clickedLabel.Text);
                Console.WriteLine("Clicked File name Log " + nameOfClickedFile);
                MessageBox.Show($"You clicked: {fileContent}");
                //make Qr 
                // string folderPath = "../../testQr/{labelData}.jpg";
                lab_label1.Text = "QR code generated successfully!";
                GetQRcode QRcodeobj = new GetQRcode(nameOfClickedFile, fileContent);
                QRcodeobj.createQrFromList();
            }
            else
            {
                MessageBox.Show("Sender is not a Label.");
            }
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
            string[] FolderFilesList = FunctionFileObject.GetFilesFromFolder();
            Console.WriteLine("folder read worked");
            foreach (var file in FolderFilesList)
            {
                Console.WriteLine(file);
            }
            CreateComponents(FolderFilesList);

        }
        private void ShowTheQrList(object sender, EventArgs e)
        {
            FormMakeImgDisplay formMakeImgDisplay = new FormMakeImgDisplay();
            this.flowLayoutPanel.Controls.Clear();


            formMakeImgDisplay.LoadImages(flowLayoutPanel, this.contentPanel);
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
    }
}
