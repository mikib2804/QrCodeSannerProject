using MyWinFormsApp;
using QRCodeApp.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QRCodeApp
{
    public partial class QrSlideShowCommponent : UserControl
    {
        public string[] qrList;
        private readonly Size originalSize_nextQrImgBox;
        private readonly Size originalSize_backQrImgBox;

        private readonly Point originalLocation_nextQrImgBox;
        private readonly Point originalLocation_backQrImgBox;

        private readonly Point originalLocation_returnToFilesPBox;
        private readonly Size originalSize_returnToFilesPBox;

        private Panel contentPanel;
        private FlowLayoutPanel flowLayoutPanel;
        private string folderSelectedName;

        public QrSlideShowCommponent(string[] qrList, string folderSelectedName, FlowLayoutPanel flowLayoutPanel, Panel contentPanel)
        {
            this.contentPanel = contentPanel;
            this.flowLayoutPanel= flowLayoutPanel;
            this.folderSelectedName = folderSelectedName;
            this.qrList = qrList;
            InitializeComponent();
            SetRoundedCorners(30, GridViewPanel);
            SetRoundedCorners(30, checkPanel);
            this.Load += loadCheckListByNames; // Attach the Load event
            originalSize_nextQrImgBox = nextQrImgBox.Size;
            originalSize_backQrImgBox = backQrImgBox.Size;
            originalLocation_nextQrImgBox = nextQrImgBox.Location;
            originalLocation_backQrImgBox = backQrImgBox.Location;

            originalLocation_returnToFilesPBox = returnToFilesPBox.Location;
            originalSize_returnToFilesPBox = returnToFilesPBox.Size;
            totalQr_checked.Text = $"{indexQr + 1}/{qrList.Length}";
            qrPanelBox.BackgroundImage = Image.FromFile(qrList[0]);//imageFile
            qrNumber.Text = (indexQr+1).ToString();
        }
        private void SetRoundedCorners(int radius,Control rounded)
        {
            // Create a GraphicsPath with rounded corners
            rounded.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(rounded.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(rounded.Width - radius, rounded.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, rounded.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                rounded.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; // Smooth the drawing
            };
        }

        private void updateTheMarkedAndTotal()
        {
            totalQr_checked.Text = $"{indexQr+1}/{qrList.Length}";

        }
        private void PopulateCheckedListBox()
        {

            if (qrList.Length==1) {
                totalQr_checked.Text = $"{1}/{qrList.Length}";
                scanedQrCheck.Items.Add(Path.GetFileName(qrList[0]));
                scanedQrCheck.SetItemChecked(0, true);
                return;
            }
            int counter = 0;
            foreach (var imageFile in qrList)
            {
                counter++;
                scanedQrCheck.Items.Add(Path.GetFileName(imageFile));
                if (counter == 1)
                {
                    scanedQrCheck.SetItemChecked(0, true);
                   
                }
                scanedQrCheck.Click += showClickedQr;

            }
        }
        private void clickAnimation(Control ImgBoxClickAnumation, Size originalSize_ImgBoxClickAnumation,Point originalLocation_ImgBoxClickAnumation)
        {
            ImgBoxClickAnumation.MouseDown += (s, e) =>
            {
                ImgBoxClickAnumation.Size = new Size((int)(originalSize_ImgBoxClickAnumation.Width * 0.9), (int)(originalSize_ImgBoxClickAnumation.Height * 0.9));
                ImgBoxClickAnumation.Location = new Point(originalLocation_ImgBoxClickAnumation.X + (originalSize_ImgBoxClickAnumation.Width - ImgBoxClickAnumation.Width) / 2,
                                                originalLocation_ImgBoxClickAnumation.Y + (originalSize_ImgBoxClickAnumation.Height - ImgBoxClickAnumation.Height) / 2);
            };
            ImgBoxClickAnumation.MouseUp += (s, e) =>
            {
                ImgBoxClickAnumation.Size = originalSize_ImgBoxClickAnumation;
                ImgBoxClickAnumation.Location = originalLocation_ImgBoxClickAnumation;
            };
        }
        private void showClickedQr(object sender, EventArgs e)
        {
            qrPanelBox.BackgroundImage = Image.FromFile(qrList[scanedQrCheck.SelectedIndex]);//imageFile
            indexQr= scanedQrCheck.SelectedIndex;

            qrNumber.Text = (scanedQrCheck.SelectedIndex+1).ToString();

        }
        private void nextQrOnClick(object sender, EventArgs e)
        {
            clickAnimation(nextQrImgBox, originalSize_nextQrImgBox, originalLocation_nextQrImgBox);
            totalQr_checked.Text = $"{qrList.Length}/{qrList.Length}";

            if (indexQr + 1<= qrList.Length - 1)
            {
               
                qrPanelBox.BackgroundImage = Image.FromFile(qrList[indexQr + 1]);//imageFile
                scanedQrCheck.SetItemChecked(indexQr+1, true);
                //totalQr_checked.Text = $"{1}/{qrList.Length}";
                if (indexQr + 1 == qrList.Length - 1)
                {
                    scanedQrCheck.SetItemChecked(indexQr+1, true);
                }
                indexQr++;
                
                qrNumber.Text = (indexQr+1).ToString();
                updateTheMarkedAndTotal();
                

            }

        }
        private void prevQrOnClick(object sender, EventArgs e)
        {
            clickAnimation(backQrImgBox, originalSize_backQrImgBox, originalLocation_backQrImgBox);
            if (indexQr - 1 >=0)
            {
                scanedQrCheck.SetItemChecked(indexQr, false);

                qrPanelBox.BackgroundImage = Image.FromFile(qrList[indexQr - 1]);//imageFile
                //updateTheMarkedAndTotal(); to enable later
                indexQr--;
                qrNumber.Text = (indexQr + 1).ToString();
            }
        }

        private void loadCheckListByNames(object sender, EventArgs e)
        {
            PopulateCheckedListBox(); 
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void returnThePanelToFilesPBox(object sender, EventArgs e)
        { 
            clickAnimation(returnToFilesPBox, originalSize_returnToFilesPBox, originalLocation_returnToFilesPBox);
            FormMakeImgDisplay formMakeImgDisplay=new FormMakeImgDisplay(flowLayoutPanel, contentPanel,this.folderSelectedName);

            formMakeImgDisplay.SowFileImages(sender, e, this.folderSelectedName);
        }
        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
