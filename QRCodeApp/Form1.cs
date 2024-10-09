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
namespace MyWinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void CreateComponents(string[] items)
        {
            // Clear previous components

            // Loop through each item and create a label for each
            int counter = 0;
            foreach (var item in items)
            {
                counter++;
                Label label = new Label
                {
                    Text = item,
                    AutoSize = true,
                    Margin = new Padding(5)
                };
                label.Click += Label_Click;
                // label.Click += (s, e) => { MessageBox.Show($"You clicked: {item}"); };
                label.Cursor = Cursors.Hand;
                label.Location = new System.Drawing.Point(100, counter * 60);
                this.Controls.Add(label);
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
                label1.Text = "QR code generated successfully!";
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
            label1.Text = "QR code generated successfully!";
            GetQRcode QRcodeobj = new GetQRcode(folderPath, "bla bla");
            QRcodeobj.createQrFromList();
            // .Save("C:/misha/code_Scanner/testQr/zText_QR_Code.jpg");
            Console.WriteLine("QR code generated successfully!");

        }
        private void btnShowFiles(object sender, EventArgs e)
        {

            GetListOfFiles FunctionFileObject = new GetListOfFiles("C:/misha/code_Scanner/QRCodeApp/obj");
            string[] FolderFilesList = FunctionFileObject.GetFilesFromFolder();
            Console.WriteLine("folder read worked");
            foreach (var file in FolderFilesList)
            {
                Console.WriteLine(file);
            }
            CreateComponents(FolderFilesList);

        }
    }
}
