using MyWinFormsApp;
using QRCodeApp.Properties;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRCodeApp
{
    internal class TextToQrGen
    {
        Logger logger = new Logger();

        public TextToQrGen() { }

        public void CreateFilesDisplay(FlowLayoutPanel mainGridPanel)
        {

            FlowLayoutPanel textBoxViewPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Anchor = AnchorStyles.None,
                Location = new Point(184, 0),
                Name = "flowLayoutPanelInner",
                Size = new Size(320, 650),
                TabIndex = 2,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.WhiteSmoke,
                
                Margin = new Padding(
                5,
                10,
                0,
                0
                ),
            };
            textBoxViewPanel.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(textBoxViewPanel.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(textBoxViewPanel.Width - radius, textBoxViewPanel.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, textBoxViewPanel.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                textBoxViewPanel.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; 
            };
            FlowLayoutPanel QRViewPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Anchor = AnchorStyles.None,
                Location = new Point(184, 0),
                Name = "flowLayoutPanelInner",
                Size = new Size(840, 650),
                TabIndex = 2,
                FlowDirection = FlowDirection.LeftToRight,
                //BackColor = Color.Green,
                //BackColor = Color.Transparent,
                BackColor = Color.WhiteSmoke,

                Margin = new Padding(
                15,
                10,
                0,
                0
                ),
            };

            QRViewPanel.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(QRViewPanel.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(QRViewPanel.Width - radius, QRViewPanel.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, QRViewPanel.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                QRViewPanel.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            };

            mainGridPanel.Controls.Add(textBoxViewPanel);
            mainGridPanel.Controls.Add(QRViewPanel);
            TextBox largeTextBox = new TextBox
            {
                Anchor = AnchorStyles.None,
                Multiline = true, // Enable multiline to allow resizing
                Width = 700, // Set width
                Height = 540, // Set height
                Location = new Point(50, 50), 
                Font = new Font("Arial", 12), 
                ForeColor = Color.Black,
                ScrollBars = ScrollBars.Vertical 
            };
            largeTextBox.Text = largeTextBox.Text.ToLower();

            FlowLayoutPanel buttonPannel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Anchor = AnchorStyles.None,
                Location = new Point(184, 0),
                Name = "flowLayoutPanelInner",
                Size = new Size(300, 70),
                TabIndex = 2,
                FlowDirection = FlowDirection.TopDown,
                BackColor = Color.Transparent,

            };

            // Create a Submit button
            PictureBox submitButton = new PictureBox
            {
                Image= (Image)Resources.qr_code_scan_1_,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 60, // Set width
                Height = 60, // Set height
                Location = new Point(500, 570),
                ForeColor = Color.White, 
                Cursor = Cursors.Hand 
            };
            ShowLoadingGif(QRViewPanel);

            submitButton.Click += (sender, e) =>
            {

                if (largeTextBox.Text != "")
                {
                    RemoveLoadingGif(QRViewPanel);
                    GetQRcode getQRcode = new GetQRcode("", largeTextBox.Text);
                    getQRcode.createQrFromTempList(QRViewPanel);
                    logger.Log("Error no text for qr generation");
                }
                
            };
            PictureBox ClearTrashButton = new PictureBox
            {
                Image = (Image)Resources.binEdited,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 30, 
                Height = 30, 
                Location = new Point(500, 570), 
                Margin = new Padding(
                 (buttonPannel.ClientSize.Width-1000)/2 ,  // Horizontal center
                 0, // vertical center
                 0,  // Right padding
                 0  // Bottom padding
                 ),
                ForeColor = Color.White,
                Cursor = Cursors.Hand 
      
            };
            // Clears the TextBox
            ClearTrashButton.Click += (sender, e) =>
            {
                largeTextBox.Text = "";
                QRViewPanel.Controls.Clear();
                ShowLoadingGif(QRViewPanel);

            };
      
            buttonPannel.Controls.Add(submitButton);
            buttonPannel.Controls.Add(ClearTrashButton);
            textBoxViewPanel.Controls.Add(buttonPannel);
            textBoxViewPanel.Controls.Add(largeTextBox);

        }
        /// 
        // Create a PictureBox to show the GIF
        ///
        private void ShowLoadingGif(FlowLayoutPanel panel)
        {
            if (panel.Controls.Count == 0)
            {
                
                FlowLayoutPanel ContantPannel = new FlowLayoutPanel
                {
                    AutoScroll = true,
                    Anchor = AnchorStyles.None,
                    Location = new Point(184, 0),
                    Name = "loadingGifPanel",
                    Size = new Size(800, 600),
                    TabIndex = 2,
                    FlowDirection = FlowDirection.TopDown,
                    BackColor = Color.Transparent,

                };

                //PictureBox loadingGif = new PictureBox
                //{
                //    Width = 400,
                //    Height = 400,
                //    Name = "loadingGif",
                //    SizeMode = PictureBoxSizeMode.StretchImage,
                //    //Dock = DockStyle.Fill, // Fill the panel
                //    Image = (Image)Resources.IMG_0876_3_,
                //    Margin = new Padding(
                // 215,  // Horizontal center
                // 140, // vertical center
                // 0,  // Right padding
                // 0  // Bottom padding
                // ),
                //};
                PictureBox loadingGif = new PictureBox
                {
                    Width = 150,
                    Height = 150,
                    Name = "loadingGif",
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    //Dock = DockStyle.Fill, // Fill the panel
                    Image = (Image)Resources.loading_7528_256,
                    Margin = new Padding(
             340,  // Horizontal center
             250, // vertical center
             0,  // Right padding
             0  // Bottom padding
             ),
                };
                ContantPannel.Controls.Add(loadingGif);
                panel.Controls.Add(ContantPannel);
            }
        }
        private void RemoveLoadingGif(FlowLayoutPanel panel)
        {
            var gifControl = panel.Controls["loadingGifPanel"];
            if (gifControl != null)
            {
                panel.Controls.Remove(gifControl);
            }
        }

    }
}
