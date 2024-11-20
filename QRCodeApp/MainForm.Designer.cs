using QRCodeApp.Properties;
using System.Diagnostics.Metrics;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
//using static MyWinFormsApp.FormMakeImgDisplay;
namespace MyWinFormsApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnQrToText;
        private Label lab_ProjectTl;
        private Label labLineStyle;
        private Button btnShowF_Files;
        private Panel leftNavBar;
        private Button btnShowQr;

        private PictureBox displayProgramImg;
        private Label labLineStyle2;
        private Panel contentPanel;
        private Label lab_label1;
        private Button loadImagesButton;
        private FlowLayoutPanel flowLayoutPanel;
        private Label created_By;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            btnShowF_Files = new Button();
            btnShowQr = new Button();
            btnQrToText = new Button();
            loadImagesButton = new Button();
            lab_label1 = new Label();
            lab_ProjectTl = new Label();
            labLineStyle = new Label();
            labLineStyle2 = new Label();
            displayProgramImg = new PictureBox();
            contentPanel = new Panel();
            leftNavBar = new Panel();
            Version = new Label();
            ScanLayOut = new Button();
            created_By = new Label();
            flowLayoutPanel = new FlowLayoutPanel();
            mainGridHelpPanel = new Panel();
            helpInfoBtn = new PictureBox();
            GridViewHelp = new Panel();
            CloseHelpIcon = new PictureBox();
            nextSlideHelp = new PictureBox();
            prevSlideHelp = new PictureBox();
            qrNumber = new Label();
            HelpImgPanelBox = new Panel();
            ((System.ComponentModel.ISupportInitialize)displayProgramImg).BeginInit();
            leftNavBar.SuspendLayout();
            flowLayoutPanel.SuspendLayout();
            mainGridHelpPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)helpInfoBtn).BeginInit();
            GridViewHelp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CloseHelpIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nextSlideHelp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)prevSlideHelp).BeginInit();
            SuspendLayout();
            // 
            // btnShowF_Files
            // 
            btnShowF_Files.Cursor = Cursors.Hand;
            btnShowF_Files.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowF_Files.ForeColor = SystemColors.HighlightText;
            btnShowF_Files.Location = new Point(12, 323);
            btnShowF_Files.Name = "btnShowF_Files";
            btnShowF_Files.Size = new Size(150, 40);
            btnShowF_Files.TabIndex = 0;
            btnShowF_Files.Text = "Show Folder Files";
            btnShowF_Files.Click += btnShowFiles;
            // 
            // btnShowQr
            // 
            btnShowQr.Location = new Point(0, 0);
            btnShowQr.Name = "btnShowQr";
            btnShowQr.Size = new Size(75, 23);
            btnShowQr.TabIndex = 0;
            // 
            // btnQrToText
            // 
            btnQrToText.Cursor = Cursors.Hand;
            btnQrToText.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQrToText.ForeColor = SystemColors.HighlightText;
            btnQrToText.Location = new Point(12, 388);
            btnQrToText.Name = "btnQrToText";
            btnQrToText.Size = new Size(150, 40);
            btnQrToText.TabIndex = 5;
            btnQrToText.Text = "Generate Qr From Text";
            btnQrToText.Click += QrFromText_Click;
            // 
            // loadImagesButton
            // 
            loadImagesButton.Cursor = Cursors.Hand;
            loadImagesButton.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loadImagesButton.ForeColor = SystemColors.HighlightText;
            loadImagesButton.Location = new Point(12, 449);
            loadImagesButton.Name = "loadImagesButton";
            loadImagesButton.Size = new Size(150, 40);
            loadImagesButton.TabIndex = 5;
            loadImagesButton.Text = "Load Folders";
            loadImagesButton.Click += ShowTheQrList;
            // 
            // lab_label1
            // 
            lab_label1.AutoSize = true;
            lab_label1.Location = new Point(70, 150);
            lab_label1.Name = "lab_label1";
            lab_label1.Size = new Size(0, 20);
            lab_label1.TabIndex = 1;
            // 
            // lab_ProjectTl
            // 
            lab_ProjectTl.AutoSize = true;
            lab_ProjectTl.FlatStyle = FlatStyle.Flat;
            lab_ProjectTl.Font = new Font("Rockwell Nova", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lab_ProjectTl.ForeColor = Color.White;
            lab_ProjectTl.Location = new Point(12, 9);
            lab_ProjectTl.Name = "lab_ProjectTl";
            lab_ProjectTl.Size = new Size(161, 62);
            lab_ProjectTl.TabIndex = 2;
            lab_ProjectTl.Text = "File Scanner \r\n Application";
            lab_ProjectTl.Click += label2_Click;
            // 
            // labLineStyle
            // 
            labLineStyle.AutoSize = true;
            labLineStyle.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            labLineStyle.ForeColor = Color.White;
            labLineStyle.Location = new Point(12, 90);
            labLineStyle.Name = "labLineStyle";
            labLineStyle.Size = new Size(148, 16);
            labLineStyle.TabIndex = 3;
            labLineStyle.Text = "                                               ";
            labLineStyle.Click += label3_Click;
            // 
            // labLineStyle2
            // 
            labLineStyle2.AutoSize = true;
            labLineStyle2.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Underline, GraphicsUnit.Point, 0);
            labLineStyle2.ForeColor = Color.White;
            labLineStyle2.Location = new Point(12, 290);
            labLineStyle2.Name = "labLineStyle2";
            labLineStyle2.Size = new Size(148, 16);
            labLineStyle2.TabIndex = 4;
            labLineStyle2.Text = "                                               ";
            labLineStyle2.Click += label4_Click;
            // 
            // displayProgramImg
            // 
            displayProgramImg.BackColor = Color.Transparent;
            displayProgramImg.ForeColor = SystemColors.ControlText;
            displayProgramImg.Image = Resources.IMG_0796;
            displayProgramImg.Location = new Point(3, 119);
            displayProgramImg.Name = "displayProgramImg";
            displayProgramImg.Size = new Size(171, 168);
            displayProgramImg.SizeMode = PictureBoxSizeMode.StretchImage;
            displayProgramImg.TabIndex = 8;
            displayProgramImg.TabStop = false;
            displayProgramImg.Click += displayProgramImg_Click;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.FromArgb(128, 128, 128);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 0);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1430, 700);
            contentPanel.TabIndex = 2;
            contentPanel.Paint += contentPanel_Paint;
            // 
            // leftNavBar
            // 
            leftNavBar.BackColor = Color.FromArgb(56, 123, 199);
            leftNavBar.Controls.Add(Version);
            leftNavBar.Controls.Add(ScanLayOut);
            leftNavBar.Controls.Add(created_By);
            leftNavBar.Controls.Add(labLineStyle2);
            leftNavBar.Controls.Add(displayProgramImg);
            leftNavBar.Controls.Add(btnQrToText);
            leftNavBar.Controls.Add(labLineStyle);
            leftNavBar.Controls.Add(lab_ProjectTl);
            leftNavBar.Controls.Add(btnShowF_Files);
            leftNavBar.Controls.Add(loadImagesButton);
            leftNavBar.Dock = DockStyle.Left;
            leftNavBar.Location = new Point(0, 0);
            leftNavBar.Name = "leftNavBar";
            leftNavBar.Size = new Size(178, 700);
            leftNavBar.TabIndex = 0;
            // 
            // Version
            // 
            Version.AutoSize = true;
            Version.ForeColor = Color.White;
            Version.Location = new Point(45, 671);
            Version.Name = "Version";
            Version.Size = new Size(89, 20);
            Version.TabIndex = 11;
            Version.Text = "Vesion: 0.1.2";
            // 
            // ScanLayOut
            // 
            ScanLayOut.BackColor = Color.Transparent;
            ScanLayOut.BackgroundImage = Resources.videoEdit;
            ScanLayOut.BackgroundImageLayout = ImageLayout.Stretch;
            ScanLayOut.Cursor = Cursors.Hand;
            ScanLayOut.FlatAppearance.BorderSize = 0;
            ScanLayOut.FlatAppearance.MouseDownBackColor = Color.Transparent;
            ScanLayOut.FlatAppearance.MouseOverBackColor = Color.Transparent;
            ScanLayOut.FlatStyle = FlatStyle.Flat;
            ScanLayOut.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ScanLayOut.Location = new Point(32, 513);
            ScanLayOut.Name = "ScanLayOut";
            ScanLayOut.Size = new Size(119, 89);
            ScanLayOut.TabIndex = 10;
            ScanLayOut.UseVisualStyleBackColor = false;
            ScanLayOut.Click += ScanLayOut_Click;
            // 
            // created_By
            // 
            created_By.AutoSize = true;
            created_By.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            created_By.ForeColor = Color.White;
            created_By.Location = new Point(23, 605);
            created_By.Name = "created_By";
            created_By.Size = new Size(144, 40);
            created_By.TabIndex = 9;
            created_By.Text = "פותח על ידי תוה\"ן©\r\n    מערכות מידע  ";
            created_By.Click += label1_Click;
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.BackgroundImageLayout = ImageLayout.Zoom;
            flowLayoutPanel.Controls.Add(mainGridHelpPanel);
            flowLayoutPanel.Font = new Font("Segoe UI Symbol", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flowLayoutPanel.ForeColor = Color.White;
            flowLayoutPanel.Location = new Point(184, 0);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Size = new Size(1245, 700);
            flowLayoutPanel.TabIndex = 2;
            flowLayoutPanel.Paint += flowLayoutPanel_Paint_1;
            // 
            // mainGridHelpPanel
            // 
            mainGridHelpPanel.BackColor = Color.Transparent;
            mainGridHelpPanel.Controls.Add(helpInfoBtn);
            mainGridHelpPanel.Controls.Add(GridViewHelp);
            mainGridHelpPanel.Location = new Point(3, 3);
            mainGridHelpPanel.Name = "mainGridHelpPanel";
            mainGridHelpPanel.Size = new Size(1231, 685);
            mainGridHelpPanel.TabIndex = 0;
            // 
            // helpInfoBtn
            // 
            helpInfoBtn.BackColor = Color.Transparent;
            helpInfoBtn.BackgroundImage = Resources.question1;
            helpInfoBtn.BackgroundImageLayout = ImageLayout.Stretch;
            helpInfoBtn.Cursor = Cursors.Hand;
            helpInfoBtn.Location = new Point(1159, 20);
            helpInfoBtn.Name = "helpInfoBtn";
            helpInfoBtn.Size = new Size(56, 48);
            helpInfoBtn.TabIndex = 9;
            helpInfoBtn.TabStop = false;
            helpInfoBtn.Click += HelpInfoBtn_Click;
            // 
            // GridViewHelp
            // 
            GridViewHelp.BackColor = Color.White;
            GridViewHelp.Controls.Add(CloseHelpIcon);
            GridViewHelp.Controls.Add(nextSlideHelp);
            GridViewHelp.Controls.Add(prevSlideHelp);
            GridViewHelp.Controls.Add(qrNumber);
            GridViewHelp.Controls.Add(HelpImgPanelBox);
            GridViewHelp.Location = new Point(145, 9);
            GridViewHelp.Name = "GridViewHelp";
            GridViewHelp.Size = new Size(983, 673);
            GridViewHelp.TabIndex = 7;
            GridViewHelp.Visible = false;
            // 
            // CloseHelpIcon
            // 
            CloseHelpIcon.BackColor = Color.Transparent;
            CloseHelpIcon.BackgroundImage = Resources.close1;
            CloseHelpIcon.BackgroundImageLayout = ImageLayout.Stretch;
            CloseHelpIcon.Cursor = Cursors.Hand;
            CloseHelpIcon.Location = new Point(944, 20);
            CloseHelpIcon.Name = "CloseHelpIcon";
            CloseHelpIcon.Size = new Size(27, 27);
            CloseHelpIcon.TabIndex = 8;
            CloseHelpIcon.TabStop = false;
            CloseHelpIcon.Click += CloseHelpIcon_Click;
            // 
            // nextSlideHelp
            // 
            nextSlideHelp.Cursor = Cursors.Hand;
            nextSlideHelp.Image = Resources.next;
            nextSlideHelp.Location = new Point(535, 629);
            nextSlideHelp.Name = "nextSlideHelp";
            nextSlideHelp.Size = new Size(31, 31);
            nextSlideHelp.SizeMode = PictureBoxSizeMode.StretchImage;
            nextSlideHelp.TabIndex = 7;
            nextSlideHelp.TabStop = false;
            nextSlideHelp.Click += NextSlideHelp_Click;
            // 
            // prevSlideHelp
            // 
            prevSlideHelp.Cursor = Cursors.Hand;
            prevSlideHelp.Image = Resources.back;
            prevSlideHelp.Location = new Point(376, 629);
            prevSlideHelp.Name = "prevSlideHelp";
            prevSlideHelp.Size = new Size(31, 31);
            prevSlideHelp.SizeMode = PictureBoxSizeMode.StretchImage;
            prevSlideHelp.TabIndex = 6;
            prevSlideHelp.TabStop = false;
            prevSlideHelp.Click += PrevSlideHelp_Click;
            // 
            // qrNumber
            // 
            qrNumber.AutoSize = true;
            qrNumber.ForeColor = Color.Black;
            qrNumber.Location = new Point(466, 697);
            qrNumber.Name = "qrNumber";
            qrNumber.Size = new Size(0, 20);
            qrNumber.TabIndex = 4;
            // 
            // HelpImgPanelBox
            // 
            HelpImgPanelBox.BackgroundImageLayout = ImageLayout.Stretch;
            HelpImgPanelBox.BorderStyle = BorderStyle.FixedSingle;
            HelpImgPanelBox.Location = new Point(45, 20);
            HelpImgPanelBox.Name = "HelpImgPanelBox";
            HelpImgPanelBox.Size = new Size(881, 594);
            HelpImgPanelBox.TabIndex = 1;
            // 
            // MainForm
            // 
            BackColor = Color.FromArgb(208, 215, 222);
            ClientSize = new Size(1430, 700);
            Controls.Add(leftNavBar);
            Controls.Add(lab_label1);
            Controls.Add(flowLayoutPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File Scanner App";
            Load += FormCheckTwo_Load;
            ((System.ComponentModel.ISupportInitialize)displayProgramImg).EndInit();
            leftNavBar.ResumeLayout(false);
            leftNavBar.PerformLayout();
            flowLayoutPanel.ResumeLayout(false);
            mainGridHelpPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)helpInfoBtn).EndInit();
            GridViewHelp.ResumeLayout(false);
            GridViewHelp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CloseHelpIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)nextSlideHelp).EndInit();
            ((System.ComponentModel.ISupportInitialize)prevSlideHelp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Button ScanLayOut;
        private Label Version;
        private Panel mainGridHelpPanel;
        private Panel GridViewHelp;
        private Label qrNumber;
        private Panel HelpImgPanelBox;
        private PictureBox nextSlideHelp;
        private PictureBox prevSlideHelp;
        private PictureBox CloseHelpIcon;
        private PictureBox helpInfoBtn;
    }
}
