using static Microsoft.WindowsAPICodePack.Shell.PropertySystem.SystemProperties.System;

namespace QRCodeApp
{
    partial class FolderFilesTextControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            richTextBoxFileConatant = new RichTextBox();
            NavPanel = new Panel();
            cleanText = new PictureBox();
            EditIconSave = new PictureBox();
            ReturnIcon = new PictureBox();
            TitelFiles = new Label();
            FileDisplayPanelControl = new FlowLayoutPanel();
            EditPanelAlert = new Panel();
            label5 = new Label();
            EditSubmitButton = new PictureBox();
            textContantPanel = new Panel();
            label2 = new Label();
            label3 = new Label();
            PasswordtextPlace = new TextBox();
            DescriptionTextPlace = new TextBox();
            closeAlertIcon = new PictureBox();
            AlertPanel = new Panel();
            pictureBox5 = new PictureBox();
            AlertLabel = new Label();
            InnerPanelContant = new Panel();
            NoBtn = new Button();
            yesBtn = new Button();
            label6 = new Label();
            filesIcon = new PictureBox();
            NavPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cleanText).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EditIconSave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ReturnIcon).BeginInit();
            EditPanelAlert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)EditSubmitButton).BeginInit();
            textContantPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)closeAlertIcon).BeginInit();
            AlertPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            InnerPanelContant.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)filesIcon).BeginInit();
            SuspendLayout();
            // 
            // richTextBoxFileConatant
            // 
            richTextBoxFileConatant.Location = new Point(139, 89);
            richTextBoxFileConatant.Name = "richTextBoxFileConatant";
            richTextBoxFileConatant.Size = new Size(1228, 766);
            richTextBoxFileConatant.TabIndex = 11;
            richTextBoxFileConatant.Text = "";
            // 
            // NavPanel
            // 
            NavPanel.Controls.Add(cleanText);
            NavPanel.Controls.Add(EditIconSave);
            NavPanel.Controls.Add(ReturnIcon);
            NavPanel.Controls.Add(TitelFiles);
            NavPanel.Location = new Point(271, 6);
            NavPanel.Name = "NavPanel";
            NavPanel.Size = new Size(1096, 76);
            NavPanel.TabIndex = 9;
            // 
            // cleanText
            // 
            cleanText.Cursor = Cursors.Hand;
            cleanText.Image = Properties.Resources.bin1;
            cleanText.Location = new Point(862, 15);
            cleanText.Name = "cleanText";
            cleanText.Size = new Size(46, 43);
            cleanText.SizeMode = PictureBoxSizeMode.StretchImage;
            cleanText.TabIndex = 13;
            cleanText.TabStop = false;
            cleanText.Click += CleanText_Click;
            // 
            // EditIconSave
            // 
            EditIconSave.Cursor = Cursors.Hand;
            EditIconSave.Image = Properties.Resources.save;
            EditIconSave.Location = new Point(934, 15);
            EditIconSave.Name = "EditIconSave";
            EditIconSave.Size = new Size(43, 43);
            EditIconSave.SizeMode = PictureBoxSizeMode.StretchImage;
            EditIconSave.TabIndex = 2;
            EditIconSave.TabStop = false;
            EditIconSave.Click += EditIconSave_Click;
            // 
            // ReturnIcon
            // 
            ReturnIcon.Cursor = Cursors.Hand;
            ReturnIcon.Image = Properties.Resources.returnfile;
            ReturnIcon.Location = new Point(1014, 15);
            ReturnIcon.Name = "ReturnIcon";
            ReturnIcon.Size = new Size(43, 43);
            ReturnIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            ReturnIcon.TabIndex = 1;
            ReturnIcon.TabStop = false;
            ReturnIcon.Click += ReturnIcon_Click;
            // 
            // TitelFiles
            // 
            TitelFiles.AutoSize = true;
            TitelFiles.BackColor = Color.Transparent;
            TitelFiles.Font = new Font("Times New Roman", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TitelFiles.ForeColor = Color.Black;
            TitelFiles.ImageAlign = ContentAlignment.MiddleRight;
            TitelFiles.Location = new Point(364, 15);
            TitelFiles.Name = "TitelFiles";
            TitelFiles.Size = new Size(235, 51);
            TitelFiles.TabIndex = 12;
            TitelFiles.Text = "File Display";
            TitelFiles.Click += TitelFiles_Click;
            // 
            // FileDisplayPanelControl
            // 
            FileDisplayPanelControl.BackColor = SystemColors.ButtonShadow;
            FileDisplayPanelControl.FlowDirection = FlowDirection.TopDown;
            FileDisplayPanelControl.Location = new Point(9, 117);
            FileDisplayPanelControl.Name = "FileDisplayPanelControl";
            FileDisplayPanelControl.Size = new Size(124, 737);
            FileDisplayPanelControl.TabIndex = 10;
            FileDisplayPanelControl.AutoScroll = true;
            // 
            // EditPanelAlert
            // 
            EditPanelAlert.BackColor = Color.LightGray;
            EditPanelAlert.Controls.Add(label5);
            EditPanelAlert.Controls.Add(EditSubmitButton);
            EditPanelAlert.Controls.Add(textContantPanel);
            EditPanelAlert.Controls.Add(closeAlertIcon);
            EditPanelAlert.ForeColor = Color.Black;
            EditPanelAlert.Location = new Point(508, 137);
            EditPanelAlert.Name = "EditPanelAlert";
            EditPanelAlert.Size = new Size(500, 402);
            EditPanelAlert.TabIndex = 14;
            EditPanelAlert.Visible = false;
            EditPanelAlert.Paint += panel3_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(163, 30);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 13;
            label5.Text = "Edit Folder";
            // 
            // EditSubmitButton
            // 
            EditSubmitButton.BackgroundImageLayout = ImageLayout.Stretch;
            EditSubmitButton.Cursor = Cursors.Hand;
            EditSubmitButton.Image = Properties.Resources.EditFolder;
            EditSubmitButton.Location = new Point(362, 145);
            EditSubmitButton.Name = "EditSubmitButton";
            EditSubmitButton.Size = new Size(125, 120);
            EditSubmitButton.SizeMode = PictureBoxSizeMode.StretchImage;
            EditSubmitButton.TabIndex = 4;
            EditSubmitButton.TabStop = false;
            // 
            // textContantPanel
            // 
            textContantPanel.BackColor = Color.Silver;
            textContantPanel.Controls.Add(label2);
            textContantPanel.Controls.Add(label3);
            textContantPanel.Controls.Add(PasswordtextPlace);
            textContantPanel.Controls.Add(DescriptionTextPlace);
            textContantPanel.Location = new Point(22, 73);
            textContantPanel.Name = "textContantPanel";
            textContantPanel.Size = new Size(317, 301);
            textContantPanel.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 138);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 17;
            label2.Text = "Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 48);
            label3.Name = "label3";
            label3.Size = new Size(164, 20);
            label3.TabIndex = 16;
            label3.Text = "Edit Folder Description:";
            // 
            // PasswordtextPlace
            // 
            PasswordtextPlace.Location = new Point(12, 186);
            PasswordtextPlace.Name = "PasswordtextPlace";
            PasswordtextPlace.Size = new Size(292, 27);
            PasswordtextPlace.TabIndex = 13;
            // 
            // DescriptionTextPlace
            // 
            DescriptionTextPlace.Location = new Point(12, 86);
            DescriptionTextPlace.Name = "DescriptionTextPlace";
            DescriptionTextPlace.Size = new Size(292, 27);
            DescriptionTextPlace.TabIndex = 12;
            // 
            // closeAlertIcon
            // 
            closeAlertIcon.BackColor = Color.Transparent;
            closeAlertIcon.BackgroundImage = Properties.Resources.close1;
            closeAlertIcon.BackgroundImageLayout = ImageLayout.Stretch;
            closeAlertIcon.Cursor = Cursors.Hand;
            closeAlertIcon.Location = new Point(453, 14);
            closeAlertIcon.Name = "closeAlertIcon";
            closeAlertIcon.Size = new Size(34, 34);
            closeAlertIcon.TabIndex = 2;
            closeAlertIcon.TabStop = false;
            closeAlertIcon.Click += CloseAlertIcon_Click;
            // 
            // AlertPanel
            // 
            AlertPanel.BackColor = Color.LightGray;
            AlertPanel.Controls.Add(pictureBox5);
            AlertPanel.Controls.Add(AlertLabel);
            AlertPanel.Controls.Add(InnerPanelContant);
            AlertPanel.ForeColor = Color.Black;
            AlertPanel.Location = new Point(568, 115);
            AlertPanel.Name = "AlertPanel";
            AlertPanel.Size = new Size(387, 211);
            AlertPanel.TabIndex = 3;
            AlertPanel.Visible = false;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = Properties.Resources.close1;
            pictureBox5.Location = new Point(342, 10);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(32, 33);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 2;
            pictureBox5.TabStop = false;
            // 
            // AlertLabel
            // 
            AlertLabel.AutoSize = true;
            AlertLabel.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AlertLabel.ForeColor = Color.Black;
            AlertLabel.Location = new Point(35, 20);
            AlertLabel.Name = "AlertLabel";
            AlertLabel.Size = new Size(292, 34);
            AlertLabel.TabIndex = 1;
            AlertLabel.Text = "Delete Folder Alert";
            AlertLabel.Click += label4_Click;
            // 
            // InnerPanelContant
            // 
            InnerPanelContant.BackColor = SystemColors.ControlLight;
            InnerPanelContant.Controls.Add(NoBtn);
            InnerPanelContant.Controls.Add(yesBtn);
            InnerPanelContant.Controls.Add(label6);
            InnerPanelContant.ForeColor = Color.Black;
            InnerPanelContant.Location = new Point(23, 87);
            InnerPanelContant.Name = "InnerPanelContant";
            InnerPanelContant.Size = new Size(347, 111);
            InnerPanelContant.TabIndex = 0;
            // 
            // NoBtn
            // 
            NoBtn.Cursor = Cursors.Hand;
            NoBtn.ForeColor = Color.Black;
            NoBtn.Location = new Point(185, 68);
            NoBtn.Name = "NoBtn";
            NoBtn.Size = new Size(94, 37);
            NoBtn.TabIndex = 4;
            NoBtn.Text = "No";
            NoBtn.UseVisualStyleBackColor = true;
            NoBtn.Click += NoBtn_Click;
            // 
            // yesBtn
            // 
            yesBtn.BackColor = SystemColors.GradientActiveCaption;
            yesBtn.Cursor = Cursors.Hand;
            yesBtn.ForeColor = Color.Black;
            yesBtn.Location = new Point(66, 68);
            yesBtn.Name = "yesBtn";
            yesBtn.Size = new Size(94, 37);
            yesBtn.TabIndex = 3;
            yesBtn.Text = "Yes";
            yesBtn.UseVisualStyleBackColor = false;
            yesBtn.Click += YesBtn_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(3, 14);
            label6.Name = "label6";
            label6.Size = new Size(332, 23);
            label6.TabIndex = 2;
            label6.Text = "Are You Sure To Delete This File?";
            // 
            // filesIcon
            // 
            filesIcon.Cursor = Cursors.Hand;
            filesIcon.Image = Properties.Resources.paper;
            filesIcon.Location = new Point(18, 21);
            filesIcon.Name = "filesIcon";
            filesIcon.Size = new Size(89, 90);
            filesIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            filesIcon.TabIndex = 15;
            filesIcon.TabStop = false;
            filesIcon.Click += FilesIcon_Click;
            // 
            // FolderFilesTextControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(filesIcon);
            Controls.Add(AlertPanel);
            Controls.Add(EditPanelAlert);
            Controls.Add(richTextBoxFileConatant);
            Controls.Add(NavPanel);
            Controls.Add(FileDisplayPanelControl);
            Name = "FolderFilesTextControl";
            Size = new Size(1382, 871);
            NavPanel.ResumeLayout(false);
            NavPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cleanText).EndInit();
            ((System.ComponentModel.ISupportInitialize)EditIconSave).EndInit();
            ((System.ComponentModel.ISupportInitialize)ReturnIcon).EndInit();
            EditPanelAlert.ResumeLayout(false);
            EditPanelAlert.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)EditSubmitButton).EndInit();
            textContantPanel.ResumeLayout(false);
            textContantPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)closeAlertIcon).EndInit();
            AlertPanel.ResumeLayout(false);
            AlertPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            InnerPanelContant.ResumeLayout(false);
            InnerPanelContant.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)filesIcon).EndInit();
            ResumeLayout(false);
        }

 


        #endregion

        private RichTextBox richTextBoxFileConatant;
        private Panel NavPanel;
        private PictureBox EditIconSave;
        private PictureBox ReturnIcon;
        private Label TitelFiles;
        private FlowLayoutPanel FileDisplayPanelControl;
        private Panel EditPanelAlert;
        private PictureBox EditSubmitButton;
        private Panel textContantPanel;
        private Label label2;
        private Label label3;
        private TextBox PasswordtextPlace;
        private TextBox DescriptionTextPlace;
        private PictureBox closeAlertIcon;
        private Label label5;
        private Panel AlertPanel;
        private Label AlertLabel;
        private Panel InnerPanelContant;
        private Label label6;
        private PictureBox pictureBox5;
        private Button NoBtn;
        private Button yesBtn;
        private PictureBox filesIcon;
        private PictureBox cleanText;
    }
}
