namespace QRCodeApp
{
    partial class QrSlideShowCommponent
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        public int indexQr=0;
        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            scanedQrCheck = new CheckedListBox();
            qrPanelBox = new Panel();
            backQrImgBox = new PictureBox();
            nextQrImgBox = new PictureBox();
            qrNumber = new Label();
            chLiTitel = new Label();
            checkPanel = new Panel();
            totalQr_checked = new Label();
            GridViewPanel = new Panel();
            returnToFilesPBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)backQrImgBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nextQrImgBox).BeginInit();
            checkPanel.SuspendLayout();
            GridViewPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)returnToFilesPBox).BeginInit();
            SuspendLayout();
            // 
            // scanedQrCheck
            // 
            scanedQrCheck.FormattingEnabled = true;
            scanedQrCheck.Location = new Point(36, 87);
            scanedQrCheck.Name = "scanedQrCheck";
            scanedQrCheck.Size = new Size(147, 598);
            scanedQrCheck.TabIndex = 0;
            scanedQrCheck.SelectedIndexChanged += checkedListBox1_SelectedIndexChanged;
            // 
            // qrPanelBox
            // 
            qrPanelBox.BackgroundImageLayout = ImageLayout.Stretch;
           
            qrPanelBox.BorderStyle = BorderStyle.FixedSingle;
            qrPanelBox.Location = new Point(141, 12);
            qrPanelBox.Name = "qrPanelBox";
            qrPanelBox.Size = new Size(670, 670);
            qrPanelBox.TabIndex = 1;
            // 
            // backQrImgBox
            // 
            backQrImgBox.Cursor = Cursors.Hand;
            backQrImgBox.Image = Properties.Resources.back;
            backQrImgBox.Location = new Point(379, 690);
            backQrImgBox.Name = "backQrImgBox";
            backQrImgBox.Size = new Size(31, 31);
            backQrImgBox.SizeMode = PictureBoxSizeMode.StretchImage;
            backQrImgBox.TabIndex = 2;
            backQrImgBox.TabStop = false;
            backQrImgBox.Click += prevQrOnClick;
            // 
            // nextQrImgBox
            // 
            nextQrImgBox.Cursor = Cursors.Hand;
            nextQrImgBox.Image = Properties.Resources.next;
            nextQrImgBox.Location = new Point(538, 690);
            nextQrImgBox.Name = "nextQrImgBox";
            nextQrImgBox.Size = new Size(31, 31);
            nextQrImgBox.SizeMode = PictureBoxSizeMode.StretchImage;
            nextQrImgBox.TabIndex = 3;
            nextQrImgBox.TabStop = false;
            nextQrImgBox.Click += nextQrOnClick;
            // 
            // qrNumber
            // 
            qrNumber.AutoSize = true;
            qrNumber.ForeColor = Color.Black;
            qrNumber.Location = new Point(466, 697);
            qrNumber.Name = "qrNumber";
            qrNumber.Size = new Size(0, 20);
            qrNumber.TabIndex = 4;
            qrNumber.Click += label1_Click;
            // 
            // chLiTitel
            // 
            chLiTitel.AutoSize = true;
            chLiTitel.Font = new Font("Rockwell Nova", 10F);
            chLiTitel.ForeColor = Color.Black;
            chLiTitel.Location = new Point(44, 29);
            chLiTitel.Name = "chLiTitel";
            chLiTitel.Size = new Size(156, 23);
            chLiTitel.TabIndex = 0;
            chLiTitel.Text = "QR files By order\r\n";
            // 
            // checkPanel
            // 
            checkPanel.BackColor = Color.White;
            checkPanel.Controls.Add(totalQr_checked);
            checkPanel.Controls.Add(chLiTitel);
            checkPanel.Controls.Add(scanedQrCheck);
            checkPanel.Location = new Point(37, 35);
            checkPanel.Name = "checkPanel";
            checkPanel.Size = new Size(220, 738);
            checkPanel.TabIndex = 5;
            // 
            // totalQr_checked
            // 
            totalQr_checked.AutoSize = true;
            totalQr_checked.ForeColor = Color.Black;
            totalQr_checked.Location = new Point(100, 690);
            totalQr_checked.Name = "totalQr_checked";
            totalQr_checked.Size = new Size(0, 20);
            totalQr_checked.TabIndex = 5;
            totalQr_checked.Click += label2_Click;
            // 
            // GridViewPanel
            // 
            GridViewPanel.BackColor = Color.White;
            GridViewPanel.Controls.Add(returnToFilesPBox);
            GridViewPanel.Controls.Add(qrNumber);
            GridViewPanel.Controls.Add(nextQrImgBox);
            GridViewPanel.Controls.Add(backQrImgBox);
            GridViewPanel.Controls.Add(qrPanelBox);
            GridViewPanel.Location = new Point(320, 35);
            GridViewPanel.Name = "GridViewPanel";
            GridViewPanel.Size = new Size(948, 738);
            GridViewPanel.TabIndex = 6;
            GridViewPanel.Paint += panel3_Paint;
            // 
            // returnToFilesPBox
            // 
            returnToFilesPBox.BackgroundImage = Properties.Resources.returnfile;
            returnToFilesPBox.BackgroundImageLayout = ImageLayout.Stretch;
            returnToFilesPBox.Cursor = Cursors.Hand;
            returnToFilesPBox.Location = new Point(858, 51);
            returnToFilesPBox.Name = "returnToFilesPBox";
            returnToFilesPBox.Size = new Size(45, 45);
            returnToFilesPBox.TabIndex = 5;
            returnToFilesPBox.TabStop = false;
            returnToFilesPBox.Click += returnThePanelToFilesPBox;
            // 
            // QrSlideShowCommponent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonShadow;
            Controls.Add(GridViewPanel);
            Controls.Add(checkPanel);
            Name = "QrSlideShowCommponent";
            Size = new Size(1300, 795);
            ((System.ComponentModel.ISupportInitialize)backQrImgBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)nextQrImgBox).EndInit();
            checkPanel.ResumeLayout(false);
            checkPanel.PerformLayout();
            GridViewPanel.ResumeLayout(false);
            GridViewPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)returnToFilesPBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private CheckedListBox scanedQrCheck;
        private Panel qrPanelBox;
        private PictureBox backQrImgBox;
        private PictureBox nextQrImgBox;
        private Label qrNumber;
        private Label chLiTitel;
        private Panel checkPanel;
        private Panel GridViewPanel;
        private Label totalQr_checked;
        private PictureBox returnToFilesPBox;
    }
}
