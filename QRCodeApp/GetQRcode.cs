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
using System.Text;
using System.Diagnostics.Metrics;
using System.Reflection;
using QRCodeApp;

namespace MyWinFormsApp
{
    public partial class GetQRcode 
    {
        //members
        List<string> qrCodeAsAsciiArtArr = new List<string>();//list to use if the qr is bigger then 1663 bytes
        string clickedFileName;
        string filePathBase;
        string textData;
        List<string> spitedFile = new List<string>();
        Logger logger=new Logger();
        public GetQRcode()
        {
        }
        //public GetQRcode(string textData)
        //{
        //    this.textData= textData ;
        //}
        public GetQRcode(string clickedFileName = "/testQr", string textData = "Provide text Error ")//fixed here
        {
            this.textData = textData;
            this.filePathBase = clickedFileName;
            bool valid = GetIsValidFile(textData);
            Console.WriteLine(valid);
            //check if is the size is under 1663 bytes 
            if (!GetIsValidFile(textData))
            {
                //run the split function
                SplitStringRecursively(textData, 1662, spitedFile);
                int counter = 0;
                foreach (var textChunk in spitedFile)
                {
                    counter++;
                    string hashing = "QRH_SQr108";
                    string NumberedtextFile = $"[id:{counter},hashing:{hashing}]\n{textChunk}";
                    //string NumberedtextFile = $"[{counter},{hashing}]\n{textChunk}";
                    Console.WriteLine($"Chunk{counter} in size{textChunk.Length}: {NumberedtextFile}");

                    MakeQr(NumberedtextFile);
                }
            }
            else
            {
                string hashing = "QRH_SQr108";
                string NumberedtextFile = $"[id:{1},hashing:{hashing}]\n{textData}";

                MakeQr(NumberedtextFile);
            }
            // QRCodeData qrCodeData = qrGenerator.CreateQrCode(textData, QRCodeGenerator.ECCLevel.Q);
            // AsciiQRCode qrCode = new AsciiQRCode(qrCodeData);
            // this.qrCodeAsAsciiArt = qrCode.GetGraphic(1);

            this.clickedFileName = Path.GetFileName(clickedFileName);
        }
        private void MakeQr(string textToQr)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(textToQr, QRCodeGenerator.ECCLevel.Q);
            AsciiQRCode qrCode = new AsciiQRCode(qrCodeData);
            this.qrCodeAsAsciiArtArr.Add(qrCode.GetGraphic(1));
            // this.qrCodeAsAsciiArt = qrCode.GetGraphic(1);

        }
        public bool GetIsValidFile(string imageBytes)
        {
            int size = Encoding.UTF8.GetByteCount(imageBytes);
            if (size > 1662)
            {
                Console.WriteLine("sizeeee is NOT valid!!:{0}", size);
                logger.Log($"sizeeee is NOT valid!!:{size}");
                return false;
            }
            Console.WriteLine("size valid!!:{0}", size);
            return true;
        }
        public void createQrFromList()
        {
            for (int chunk = 0; chunk < qrCodeAsAsciiArtArr.Count; chunk++)
            {

                createBitMapImage(qrCodeAsAsciiArtArr[chunk], chunk, qrCodeAsAsciiArtArr.Count);
            }
        }
        public void createQrFromTempList(FlowLayoutPanel QRViewPanel)
        {
            for (int chunk = 0; chunk < qrCodeAsAsciiArtArr.Count; chunk++)
            {

                createTempImage(qrCodeAsAsciiArtArr[chunk],QRViewPanel);
            }
        }
        public void checkIfTheFolderExists(string folder)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                Console.WriteLine($"Created directory: {folder}");
            }
        }
        private void createTempImage(string textFromTextBox, FlowLayoutPanel QRViewPanel)
        {
            PictureBox qrCodePictureBox = new PictureBox
            {
                Width = 600,
                Height = 600,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Dock = DockStyle.Top,
                Margin = new System.Windows.Forms.Padding(120, 0, 0, 0),
            };
            Font font = new Font("Courier New", 12, FontStyle.Regular, GraphicsUnit.Pixel);
            SizeF textSize;
            using (Bitmap tempBitmap = new Bitmap(1, 1))
            {
                using (Graphics imageBinaryGraphics = Graphics.FromImage(tempBitmap))
                {
                    textSize = imageBinaryGraphics.MeasureString(textFromTextBox, font);
                }
            }
            Bitmap bitmap = new Bitmap((int)textSize.Width + 10, (int)textSize.Height + 10);  // Add some padding
            using (Graphics imageBinaryGraphics = Graphics.FromImage(bitmap))
            {
                imageBinaryGraphics.Clear(Color.White);
                using (Brush textBrush = new SolidBrush(Color.Black))
                {
                    imageBinaryGraphics.DrawString(textFromTextBox, font, textBrush, new Point(-30, 0));
                }
            }
            qrCodePictureBox.Image = bitmap;
            QRViewPanel.Controls.Add(qrCodePictureBox);
        }
        private void createBitMapImage(string qrCodeData, int chunk,int filesAmount)
        {
            Font font = new Font("Courier New", 12, FontStyle.Regular, GraphicsUnit.Pixel);
            SizeF textSize;
            string baseUrl = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo dirInfo = Directory.GetParent( this.filePathBase);
            string lastFolderName = dirInfo.Name;//get the selected folder name

            string baseUrlConcat = Path.GetFullPath(Path.Combine(baseUrl, "..", "..",".."));
            //string relativeDirectory = "../../testQr/";
            string relativeDirectory = Path.Combine(baseUrlConcat, "testQr");
            checkIfTheFolderExists(relativeDirectory);
            // string fileName = String.Format("ImageQR_Code{0}.jpg", chunk);
            string fileName = String.Format("{0}{1}.jpg", this.clickedFileName, chunk);
            relativeDirectory = Path.Combine(relativeDirectory, lastFolderName);
            // string fileName = "ImageQR_Code{chank}.jpg";
            checkIfTheFolderExists(relativeDirectory);
            
                relativeDirectory = Path.Combine(relativeDirectory, this.clickedFileName);//creates a new folder just for the file
            
            string fullPath = Path.Combine(relativeDirectory, fileName);
            using (Bitmap tempBitmap = new Bitmap(1, 1))
            {
                using (Graphics imageBinaryGraphics = Graphics.FromImage(tempBitmap))
                {
                    textSize = imageBinaryGraphics.MeasureString(qrCodeData, font);

                }
            }
            using (Bitmap bitmap = new Bitmap((int)textSize.Width, (int)textSize.Height))
            {
                using (Graphics imageBinaryGraphics = Graphics.FromImage(bitmap))
                {
                    imageBinaryGraphics.Clear(Color.White);
                    using (Brush textBrush = new SolidBrush(Color.Black))
                    {
                        imageBinaryGraphics.DrawString(qrCodeData, font, textBrush, new Point(-30, 0));
                    }
                }
                checkIfTheFolderExists(relativeDirectory);
                bitmap.Save(fullPath, ImageFormat.Png);//saves the image in "ImageQR_Code{0}.jpg", chunk

            }
        }

        static void SplitStringRecursively(string input, int byteLimit, List<string> result)
        {
            if (string.IsNullOrEmpty(input))
            {
                return;
            }
            int byteCount = Encoding.UTF8.GetByteCount(input);
            if (byteCount <= byteLimit)
            {
                result.Add(input);
                return;
            }
            int midIndex = input.Length / 2;
            string firstHalf = input.Substring(0, midIndex);
            string secondHalf = input.Substring(midIndex);

            SplitStringRecursively(firstHalf, byteLimit, result);
            SplitStringRecursively(secondHalf, byteLimit, result);
        }
    }


}