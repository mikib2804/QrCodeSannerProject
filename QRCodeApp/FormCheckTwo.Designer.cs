using System.Diagnostics.Metrics;
using System.Reflection;
using System.Windows.Forms;
//using static MyWinFormsApp.FormMakeImgDisplay;
namespace MyWinFormsApp
{
    partial class FormCheckTwo
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnQrToText;
        private Label lab_ProjectTl;
        private Button btnShowAllQrFiles;
        private Button btnTreeView;
        private Label labLineStyle;
        private Button btnShowF_Files;
        private Panel leftNavBar;
        private Button btnCloseBar;
        private Button btnShowQr;

        private Label displayProgramImg;
        private Label labLineStyle2;
        private Panel contentPanel;
        private Label lab_label1;
        private Button loadImagesButton;
        private FlowLayoutPanel flowLayoutPanel;//not Shure if its the correct type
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCheckTwo));
            btnTreeView = new Button();
            btnShowF_Files = new Button();
            btnShowAllQrFiles = new Button();
            btnShowQr = new Button();
            btnQrToText = new Button();
            loadImagesButton = new Button();
            btnCloseBar = new Button();
            lab_label1 = new Label();
            lab_ProjectTl = new Label();
            labLineStyle = new Label();
            labLineStyle2 = new Label();
            displayProgramImg = new Label();
            contentPanel = new Panel();
            leftNavBar = new Panel();
            flowLayoutPanel = new FlowLayoutPanel();
            leftNavBar.SuspendLayout();
            SuspendLayout();
            // 
            // btnTreeView
            // 
            btnTreeView.Cursor = Cursors.Hand;
            btnTreeView.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTreeView.ForeColor = SystemColors.HighlightText;
            btnTreeView.Location = new Point(12, 331);
            btnTreeView.Name = "btnTreeView";
            btnTreeView.Size = new Size(150, 40);
            btnTreeView.TabIndex = 1;
            btnTreeView.Text = "Show folder Tree view";
            // 
            // btnShowF_Files
            // 
            btnShowF_Files.Cursor = Cursors.Hand;
            btnShowF_Files.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowF_Files.ForeColor = SystemColors.HighlightText;
            btnShowF_Files.Location = new Point(12, 268);
            btnShowF_Files.Name = "btnShowF_Files";
            btnShowF_Files.Size = new Size(150, 40);
            btnShowF_Files.TabIndex = 0;
            btnShowF_Files.Text = "Show Folder Files";
            btnShowF_Files.Click += btnShowFiles;
            // 
            // btnShowAllQrFiles
            // 
            btnShowAllQrFiles.Cursor = Cursors.Hand;
            btnShowAllQrFiles.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowAllQrFiles.ForeColor = SystemColors.HighlightText;
            btnShowAllQrFiles.Location = new Point(12, 390);
            btnShowAllQrFiles.Name = "btnShowAllQrFiles";
            btnShowAllQrFiles.Size = new Size(150, 40);
            btnShowAllQrFiles.TabIndex = 4;
            btnShowAllQrFiles.Text = "Show All Qr  Files";
            // 
            // btnShowQr
            // 
            btnShowQr.Cursor = Cursors.Hand;
            btnShowQr.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowQr.ForeColor = SystemColors.HighlightText;
            btnShowQr.Location = new Point(12, 450);
            btnShowQr.Name = "btnShowQr";
            btnShowQr.Size = new Size(150, 40);
            btnShowQr.TabIndex = 5;
            btnShowQr.Text = "Generate Qr ToText";
            // 
            // btnQrToText
            // 
            btnQrToText.Cursor = Cursors.Hand;
            btnQrToText.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQrToText.ForeColor = SystemColors.HighlightText;
            btnQrToText.Location = new Point(12, 450);
            btnQrToText.Name = "btnQrToText";
            btnQrToText.Size = new Size(150, 40);
            btnQrToText.TabIndex = 5;
            btnQrToText.Text = "Generate Qr ToText";
            btnQrToText.Click += btnQrToText_Click;
            // 
            // loadImagesButton
            // 
            loadImagesButton.Cursor = Cursors.Hand;
            loadImagesButton.Font = new Font("Microsoft Sans Serif", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loadImagesButton.ForeColor = SystemColors.HighlightText;
            loadImagesButton.Location = new Point(12, 510);
            loadImagesButton.Name = "loadImagesButton";
            loadImagesButton.Size = new Size(150, 40);
            loadImagesButton.TabIndex = 5;
            loadImagesButton.Text = "Load Images Button ";
            //loadImagesButton.Click += ShowTheQrList;
            loadImagesButton.Click += showEditedQrFolders;
            // 
            // btnCloseBar
            // 
            btnCloseBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCloseBar.BackColor = Color.Transparent;
            btnCloseBar.Cursor = Cursors.Hand;
            btnCloseBar.FlatAppearance.BorderSize = 0;
            btnCloseBar.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnCloseBar.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnCloseBar.FlatStyle = FlatStyle.Flat;
            btnCloseBar.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCloseBar.ForeColor = SystemColors.ControlLightLight;
            btnCloseBar.Location = new Point(132, 645);
            btnCloseBar.Margin = new Padding(0);
            btnCloseBar.Name = "btnCloseBar";
            btnCloseBar.Size = new Size(43, 35);
            btnCloseBar.TabIndex = 7;
            btnCloseBar.Text = "◀";
            btnCloseBar.UseVisualStyleBackColor = false;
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
            lab_ProjectTl.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lab_ProjectTl.ForeColor = Color.White;
            lab_ProjectTl.Location = new Point(12, 32);
            lab_ProjectTl.Name = "lab_ProjectTl";
            lab_ProjectTl.Size = new Size(155, 58);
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
            labLineStyle2.Location = new Point(9, 217);
            labLineStyle2.Name = "labLineStyle2";
            labLineStyle2.Size = new Size(148, 16);
            labLineStyle2.TabIndex = 4;
            labLineStyle2.Text = "                                               ";
            labLineStyle2.Click += label4_Click;
            // 
            // displayProgramImg
            // 
            displayProgramImg.BackgroundImageLayout = ImageLayout.Center;
            displayProgramImg.FlatStyle = FlatStyle.Flat;
            displayProgramImg.Image = (Image)resources.GetObject("displayProgramImg.Image");
            displayProgramImg.Location = new Point(42, 129);
            displayProgramImg.Name = "displayProgramImg";
            displayProgramImg.Size = new Size(87, 85);
            displayProgramImg.TabIndex = 8;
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
            leftNavBar.Controls.Add(labLineStyle2);
            leftNavBar.Controls.Add(displayProgramImg);
            leftNavBar.Controls.Add(btnCloseBar);
            leftNavBar.Controls.Add(btnQrToText);
            leftNavBar.Controls.Add(btnShowAllQrFiles);
            leftNavBar.Controls.Add(labLineStyle);
            leftNavBar.Controls.Add(lab_ProjectTl);
            leftNavBar.Controls.Add(btnShowF_Files);
            leftNavBar.Controls.Add(btnTreeView);
            leftNavBar.Controls.Add(loadImagesButton);
            leftNavBar.Dock = DockStyle.Left;
            leftNavBar.Location = new Point(0, 0);
            leftNavBar.Name = "leftNavBar";
            leftNavBar.Size = new Size(178, 700);
            leftNavBar.TabIndex = 0;
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.Location = new Point(184, 0);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Size = new Size(1245, 700);
            flowLayoutPanel.TabIndex = 2;
            flowLayoutPanel.Paint += flowLayoutPanel_Paint_1;
            // 
            // FormCheckTwo
            // 
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // Prevent resizing
            this.MaximizeBox = false; // Optionally, disable the maximize button
            BackColor = Color.FromArgb(208, 215, 222);
            ClientSize = new Size(1430, 700);
            Controls.Add(leftNavBar);
            Controls.Add(lab_label1);
            Controls.Add(flowLayoutPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormCheckTwo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My App";
            Load += FormCheckTwo_Load;
            leftNavBar.ResumeLayout(false);
            leftNavBar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        //private Panel folderSelectPanel;
        //private Button button1;
        //private Label dropFilesLabel;
        //private Button selectFolderButton;
    }
}
