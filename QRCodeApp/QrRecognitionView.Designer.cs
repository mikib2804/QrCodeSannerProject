
using System.Windows.Forms;

namespace QRCodeApp
{
    partial class QrRecognitionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(QrRecognitionView));
            panel1 = new Panel();
            folderizeButton = new PictureBox();
            startCamScanIcon = new PictureBox();
            downalodTextFileIcon = new PictureBox();
            qrScanWindowPanel = new Panel();
            fpsLabel = new Label();
            comboBoxSelectCam = new ComboBox();
            chooseDevice = new PictureBox();
            loadingGif = new PictureBox();
            closewindowIcon = new PictureBox();
            resizePanel = new Panel();
            minusIcon = new PictureBox();
            zoomIcon = new PictureBox();
            CameraViewPanel = new Panel();
            allcontant_FolderPanel = new Panel();
            CreatFolderButton = new PictureBox();
            contant_MakeFolderPanel = new Panel();
            Password = new Label();
            FolderDescription = new Label();
            folderName = new Label();
            passwordTextBox = new TextBox();
            descriptionTextBox = new TextBox();
            fNameTextBox = new TextBox();
            CloseFolderAddIco = new PictureBox();
            QrFileTextBox = new TextBox();
            cleanText = new PictureBox();
            addNewTextFile = new PictureBox();
            textFilesShow = new FlowLayoutPanel();
            addFilePanel2 = new Panel();
            addFileTitel = new Label();
            createFile = new Button();
            fileNameBox = new TextBox();
            closeAddFile = new PictureBox();
            saveEditedFile = new PictureBox();
            copyBtn = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)folderizeButton).BeginInit();
            ((System.ComponentModel.ISupportInitialize)startCamScanIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)downalodTextFileIcon).BeginInit();
            qrScanWindowPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chooseDevice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)loadingGif).BeginInit();
            ((System.ComponentModel.ISupportInitialize)closewindowIcon).BeginInit();
            resizePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)minusIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)zoomIcon).BeginInit();
            allcontant_FolderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CreatFolderButton).BeginInit();
            contant_MakeFolderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CloseFolderAddIco).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cleanText).BeginInit();
            ((System.ComponentModel.ISupportInitialize)addNewTextFile).BeginInit();
            addFilePanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)closeAddFile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)saveEditedFile).BeginInit();
            ((System.ComponentModel.ISupportInitialize)copyBtn).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(folderizeButton);
            panel1.Controls.Add(startCamScanIcon);
            panel1.Controls.Add(downalodTextFileIcon);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1278, 77);
            panel1.TabIndex = 0;
            // 
            // folderizeButton
            // 
            folderizeButton.Cursor = Cursors.Hand;
            folderizeButton.Image = Properties.Resources.Folderizeicon;
            folderizeButton.Location = new Point(190, 17);
            folderizeButton.Name = "folderizeButton";
            folderizeButton.Size = new Size(55, 52);
            folderizeButton.SizeMode = PictureBoxSizeMode.StretchImage;
            folderizeButton.TabIndex = 3;
            folderizeButton.TabStop = false;
            folderizeButton.Click += folderizeButton_Click;
            // 
            // startCamScanIcon
            // 
            startCamScanIcon.BackgroundImage = Properties.Resources.qr_code;
            startCamScanIcon.BackgroundImageLayout = ImageLayout.Stretch;
            startCamScanIcon.Cursor = Cursors.Hand;
            startCamScanIcon.Location = new Point(109, 17);
            startCamScanIcon.Name = "startCamScanIcon";
            startCamScanIcon.Size = new Size(55, 52);
            startCamScanIcon.TabIndex = 2;
            startCamScanIcon.TabStop = false;
            startCamScanIcon.Click += StartCamScanIcon_Click;
            // 
            // downalodTextFileIcon
            // 
            downalodTextFileIcon.BackgroundImage = Properties.Resources.file;
            downalodTextFileIcon.BackgroundImageLayout = ImageLayout.Stretch;
            downalodTextFileIcon.Cursor = Cursors.Hand;
            downalodTextFileIcon.Location = new Point(35, 17);
            downalodTextFileIcon.Name = "downalodTextFileIcon";
            downalodTextFileIcon.Size = new Size(47, 48);
            downalodTextFileIcon.TabIndex = 1;
            downalodTextFileIcon.TabStop = false;
            downalodTextFileIcon.Click += DownalodTextFileIcon_Click;
            // 
            // qrScanWindowPanel
            // 
            qrScanWindowPanel.BackColor = SystemColors.ButtonShadow;
            qrScanWindowPanel.Controls.Add(fpsLabel);
            qrScanWindowPanel.Controls.Add(comboBoxSelectCam);
            qrScanWindowPanel.Controls.Add(chooseDevice);
            qrScanWindowPanel.Controls.Add(loadingGif);
            qrScanWindowPanel.Controls.Add(closewindowIcon);
            qrScanWindowPanel.Controls.Add(resizePanel);
            qrScanWindowPanel.Controls.Add(CameraViewPanel);
            qrScanWindowPanel.Location = new Point(309, 203);
            qrScanWindowPanel.Name = "qrScanWindowPanel";
            qrScanWindowPanel.Size = new Size(697, 603);
            qrScanWindowPanel.TabIndex = 3;
            qrScanWindowPanel.Visible = false;
            qrScanWindowPanel.Paint += qrScanWindowPanel_Paint;
            // 
            // fpsLabel
            // 
            fpsLabel.AutoSize = true;
            fpsLabel.ForeColor = Color.Black;
            fpsLabel.Location = new Point(0, 470);
            fpsLabel.Name = "fpsLabel";
            fpsLabel.Size = new Size(29, 20);
            fpsLabel.TabIndex = 6;
            fpsLabel.Text = "fps";
            // 
            // comboBoxSelectCam
            // 
            comboBoxSelectCam.Cursor = Cursors.Hand;
            comboBoxSelectCam.FormattingEnabled = true;
            comboBoxSelectCam.Location = new Point(200, 3);
            comboBoxSelectCam.Name = "comboBoxSelectCam";
            comboBoxSelectCam.Size = new Size(301, 28);
            comboBoxSelectCam.TabIndex = 4;
            comboBoxSelectCam.Visible = false;
            comboBoxSelectCam.SelectedIndexChanged += comboBoxSelectCam_SelectedIndexChanged;
            // 
            // chooseDevice
            // 
            chooseDevice.Cursor = Cursors.Hand;
            chooseDevice.Image = Properties.Resources.device12;
            chooseDevice.Location = new Point(9, 14);
            chooseDevice.Name = "chooseDevice";
            chooseDevice.Size = new Size(53, 55);
            chooseDevice.SizeMode = PictureBoxSizeMode.StretchImage;
            chooseDevice.TabIndex = 5;
            chooseDevice.TabStop = false;
            chooseDevice.Click += ChooseDevice_Click;
            // 
            // loadingGif
            // 
            loadingGif.BackgroundImageLayout = ImageLayout.Stretch;
            loadingGif.Image = Properties.Resources.loading_7528_256;
            loadingGif.Location = new Point(18, 511);
            loadingGif.Name = "loadingGif";
            loadingGif.Size = new Size(44, 44);
            loadingGif.SizeMode = PictureBoxSizeMode.StretchImage;
            loadingGif.TabIndex = 4;
            loadingGif.TabStop = false;
            // 
            // closewindowIcon
            // 
            closewindowIcon.BackColor = Color.Transparent;
            closewindowIcon.BackgroundImage = Properties.Resources.close1;
            closewindowIcon.BackgroundImageLayout = ImageLayout.Stretch;
            closewindowIcon.Cursor = Cursors.Hand;
            closewindowIcon.Location = new Point(644, 14);
            closewindowIcon.Name = "closewindowIcon";
            closewindowIcon.Size = new Size(34, 34);
            closewindowIcon.TabIndex = 1;
            closewindowIcon.TabStop = false;
            closewindowIcon.Click += closewindowIcon_Click;
            // 
            // resizePanel
            // 
            resizePanel.BackColor = SystemColors.ButtonFace;
            resizePanel.Controls.Add(minusIcon);
            resizePanel.Controls.Add(zoomIcon);
            resizePanel.Location = new Point(18, 153);
            resizePanel.Name = "resizePanel";
            resizePanel.Size = new Size(39, 101);
            resizePanel.TabIndex = 3;
            // 
            // minusIcon
            // 
            minusIcon.BackColor = Color.White;
            minusIcon.BackgroundImage = Properties.Resources.minus;
            minusIcon.BackgroundImageLayout = ImageLayout.Stretch;
            minusIcon.Cursor = Cursors.Hand;
            minusIcon.Location = new Point(2, 54);
            minusIcon.Name = "minusIcon";
            minusIcon.Size = new Size(34, 34);
            minusIcon.TabIndex = 4;
            minusIcon.TabStop = false;
            minusIcon.Click += MinusIcon_Click;
            // 
            // zoomIcon
            // 
            zoomIcon.BackColor = Color.White;
            zoomIcon.BackgroundImage = Properties.Resources.plus;
            zoomIcon.BackgroundImageLayout = ImageLayout.Stretch;
            zoomIcon.Cursor = Cursors.Hand;
            zoomIcon.Location = new Point(2, 14);
            zoomIcon.Name = "zoomIcon";
            zoomIcon.Size = new Size(34, 34);
            zoomIcon.TabIndex = 0;
            zoomIcon.TabStop = false;
            zoomIcon.Click += zoomIcon_Click;
            // 
            // CameraViewPanel
            // 
            CameraViewPanel.BackColor = Color.White;
            CameraViewPanel.Location = new Point(77, 37);
            CameraViewPanel.Name = "CameraViewPanel";
            CameraViewPanel.Size = new Size(550, 550);
            CameraViewPanel.TabIndex = 2;
            CameraViewPanel.Paint += DrawingPanel_Paint;
            // 
            // allcontant_FolderPanel
            // 
            allcontant_FolderPanel.BackColor = Color.LightGray;
            allcontant_FolderPanel.Controls.Add(CreatFolderButton);
            allcontant_FolderPanel.Controls.Add(contant_MakeFolderPanel);
            allcontant_FolderPanel.Controls.Add(CloseFolderAddIco);
            allcontant_FolderPanel.ForeColor = Color.Black;
            allcontant_FolderPanel.Location = new Point(389, 179);
            allcontant_FolderPanel.Name = "allcontant_FolderPanel";
            allcontant_FolderPanel.Size = new Size(500, 402);
            allcontant_FolderPanel.TabIndex = 7;
            allcontant_FolderPanel.Visible = false;
            // 
            // CreatFolderButton
            // 
            CreatFolderButton.BackgroundImageLayout = ImageLayout.Stretch;
            CreatFolderButton.Cursor = Cursors.Hand;
            CreatFolderButton.Image = Properties.Resources.FolderSubmit;
            CreatFolderButton.Location = new Point(362, 145);
            CreatFolderButton.Name = "CreatFolderButton";
            CreatFolderButton.Size = new Size(125, 120);
            CreatFolderButton.SizeMode = PictureBoxSizeMode.StretchImage;
            CreatFolderButton.TabIndex = 4;
            CreatFolderButton.TabStop = false;
            CreatFolderButton.Click += CreatFolderButton_Click;
            // 
            // contant_MakeFolderPanel
            // 
            contant_MakeFolderPanel.BackColor = Color.Silver;
            contant_MakeFolderPanel.Controls.Add(Password);
            contant_MakeFolderPanel.Controls.Add(FolderDescription);
            contant_MakeFolderPanel.Controls.Add(folderName);
            contant_MakeFolderPanel.Controls.Add(passwordTextBox);
            contant_MakeFolderPanel.Controls.Add(descriptionTextBox);
            contant_MakeFolderPanel.Controls.Add(fNameTextBox);
            contant_MakeFolderPanel.Location = new Point(22, 38);
            contant_MakeFolderPanel.Name = "contant_MakeFolderPanel";
            contant_MakeFolderPanel.Size = new Size(317, 336);
            contant_MakeFolderPanel.TabIndex = 3;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Location = new Point(12, 181);
            Password.Name = "Password";
            Password.Size = new Size(70, 20);
            Password.TabIndex = 17;
            Password.Text = "Password";
            // 
            // FolderDescription
            // 
            FolderDescription.AutoSize = true;
            FolderDescription.Location = new Point(12, 91);
            FolderDescription.Name = "FolderDescription";
            FolderDescription.Size = new Size(134, 20);
            FolderDescription.TabIndex = 16;
            FolderDescription.Text = "Folder Description:";
            // 
            // folderName
            // 
            folderName.AutoSize = true;
            folderName.Location = new Point(12, 14);
            folderName.Name = "folderName";
            folderName.Size = new Size(98, 20);
            folderName.TabIndex = 15;
            folderName.Text = "Folder Name:";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(12, 215);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.Size = new Size(292, 27);
            passwordTextBox.TabIndex = 13;
            // 
            // descriptionTextBox
            // 
            descriptionTextBox.Location = new Point(12, 129);
            descriptionTextBox.Name = "descriptionTextBox";
            descriptionTextBox.Size = new Size(292, 27);
            descriptionTextBox.TabIndex = 12;
            // 
            // fNameTextBox
            // 
            fNameTextBox.Location = new Point(12, 43);
            fNameTextBox.Name = "fNameTextBox";
            fNameTextBox.Size = new Size(292, 27);
            fNameTextBox.TabIndex = 11;
            // 
            // CloseFolderAddIco
            // 
            CloseFolderAddIco.BackColor = Color.Transparent;
            CloseFolderAddIco.BackgroundImage = Properties.Resources.close1;
            CloseFolderAddIco.BackgroundImageLayout = ImageLayout.Stretch;
            CloseFolderAddIco.Cursor = Cursors.Hand;
            CloseFolderAddIco.Location = new Point(453, 14);
            CloseFolderAddIco.Name = "CloseFolderAddIco";
            CloseFolderAddIco.Size = new Size(34, 34);
            CloseFolderAddIco.TabIndex = 2;
            CloseFolderAddIco.TabStop = false;
            CloseFolderAddIco.Click += CloseFolderAddIco_Click;
            // 
            // QrFileTextBox
            // 
            QrFileTextBox.BackColor = Color.WhiteSmoke;
            QrFileTextBox.ForeColor = SystemColors.InfoText;
            QrFileTextBox.Location = new Point(109, 133);
            QrFileTextBox.Multiline = true;
            QrFileTextBox.Name = "QrFileTextBox";
            QrFileTextBox.ScrollBars = ScrollBars.Both;
            QrFileTextBox.Size = new Size(1088, 764);
            QrFileTextBox.TabIndex = 1;
            QrFileTextBox.TextChanged += textBox1_TextChanged;
            // 
            // cleanText
            // 
            cleanText.Cursor = Cursors.Hand;
            cleanText.Image = Properties.Resources.bin1;
            cleanText.Location = new Point(1213, 96);
            cleanText.Name = "cleanText";
            cleanText.Size = new Size(46, 46);
            cleanText.SizeMode = PictureBoxSizeMode.StretchImage;
            cleanText.TabIndex = 4;
            cleanText.TabStop = false;
            cleanText.Click += cleanText_empty;
            // 
            // addNewTextFile
            // 
            addNewTextFile.Cursor = Cursors.Hand;
            addNewTextFile.Image = Properties.Resources.plus_button;
            addNewTextFile.Location = new Point(1213, 188);
            addNewTextFile.Name = "addNewTextFile";
            addNewTextFile.Size = new Size(46, 46);
            addNewTextFile.SizeMode = PictureBoxSizeMode.StretchImage;
            addNewTextFile.TabIndex = 5;
            addNewTextFile.TabStop = false;
            addNewTextFile.Click += AddNewTextFile_Click;
            // 
            // textFilesShow
            // 
            textFilesShow.BackColor = Color.Gray;
            textFilesShow.BorderStyle = BorderStyle.FixedSingle;
            textFilesShow.Location = new Point(109, 83);
            textFilesShow.Name = "textFilesShow";
            textFilesShow.Size = new Size(1088, 44);
            textFilesShow.TabIndex = 0;
            // 
            // addFilePanel2
            // 
            addFilePanel2.Controls.Add(addFileTitel);
            addFilePanel2.Controls.Add(createFile);
            addFilePanel2.Controls.Add(fileNameBox);
            addFilePanel2.Controls.Add(closeAddFile);
            addFilePanel2.ForeColor = Color.Black;
            addFilePanel2.Location = new Point(1012, 188);
            addFilePanel2.Name = "addFilePanel2";
            addFilePanel2.Size = new Size(160, 125);
            addFilePanel2.TabIndex = 6;
            addFilePanel2.Visible = false;
            // 
            // addFileTitel
            // 
            addFileTitel.AutoSize = true;
            addFileTitel.Location = new Point(41, 15);
            addFileTitel.Name = "addFileTitel";
            addFileTitel.Size = new Size(64, 20);
            addFileTitel.TabIndex = 5;
            addFileTitel.Text = "Add File";
            addFileTitel.Click += label1_Click;
            // 
            // createFile
            // 
            createFile.Cursor = Cursors.Hand;
            createFile.ForeColor = Color.Black;
            createFile.Location = new Point(32, 85);
            createFile.Name = "createFile";
            createFile.Size = new Size(94, 29);
            createFile.TabIndex = 4;
            createFile.Text = "Create File";
            createFile.UseVisualStyleBackColor = true;
            createFile.Click += CreateFile_Click;
            // 
            // fileNameBox
            // 
            fileNameBox.Location = new Point(14, 52);
            fileNameBox.Name = "fileNameBox";
            fileNameBox.Size = new Size(134, 27);
            fileNameBox.TabIndex = 3;
            // 
            // closeAddFile
            // 
            closeAddFile.BackColor = Color.Transparent;
            closeAddFile.BackgroundImage = Properties.Resources.close1;
            closeAddFile.BackgroundImageLayout = ImageLayout.Stretch;
            closeAddFile.Cursor = Cursors.Hand;
            closeAddFile.Location = new Point(129, 15);
            closeAddFile.Name = "closeAddFile";
            closeAddFile.Size = new Size(19, 18);
            closeAddFile.TabIndex = 2;
            closeAddFile.TabStop = false;
            closeAddFile.Click += CloseAddFile_Click;
            // 
            // saveEditedFile
            // 
            saveEditedFile.Cursor = Cursors.Hand;
            saveEditedFile.Image = (Image)resources.GetObject("saveEditedFile.Image");
            saveEditedFile.Location = new Point(1213, 267);
            saveEditedFile.Name = "saveEditedFile";
            saveEditedFile.Size = new Size(46, 46);
            saveEditedFile.SizeMode = PictureBoxSizeMode.StretchImage;
            saveEditedFile.TabIndex = 8;
            saveEditedFile.TabStop = false;
            saveEditedFile.Click += SaveEditedFile_Click;
            // 
            // copyBtn
            // 
            copyBtn.Cursor = Cursors.Hand;
            copyBtn.Image = Properties.Resources.copy;
            copyBtn.Location = new Point(57, 142);
            copyBtn.Name = "copyBtn";
            copyBtn.Size = new Size(25, 27);
            copyBtn.SizeMode = PictureBoxSizeMode.StretchImage;
            copyBtn.TabIndex = 9;
            copyBtn.TabStop = false;
            copyBtn.Click += copyBtn_Click;
            // 
            // QrRecognitionView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(copyBtn);
            Controls.Add(saveEditedFile);
            Controls.Add(allcontant_FolderPanel);
            Controls.Add(addFilePanel2);
            Controls.Add(textFilesShow);
            Controls.Add(addNewTextFile);
            Controls.Add(cleanText);
            Controls.Add(qrScanWindowPanel);
            Controls.Add(QrFileTextBox);
            Controls.Add(panel1);
            Name = "QrRecognitionView";
            Size = new Size(1278, 916);
            Load += QrRecognitionView_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)folderizeButton).EndInit();
            ((System.ComponentModel.ISupportInitialize)startCamScanIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)downalodTextFileIcon).EndInit();
            qrScanWindowPanel.ResumeLayout(false);
            qrScanWindowPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chooseDevice).EndInit();
            ((System.ComponentModel.ISupportInitialize)loadingGif).EndInit();
            ((System.ComponentModel.ISupportInitialize)closewindowIcon).EndInit();
            resizePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)minusIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)zoomIcon).EndInit();
            allcontant_FolderPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CreatFolderButton).EndInit();
            contant_MakeFolderPanel.ResumeLayout(false);
            contant_MakeFolderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CloseFolderAddIco).EndInit();
            ((System.ComponentModel.ISupportInitialize)cleanText).EndInit();
            ((System.ComponentModel.ISupportInitialize)addNewTextFile).EndInit();
            addFilePanel2.ResumeLayout(false);
            addFilePanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)closeAddFile).EndInit();
            ((System.ComponentModel.ISupportInitialize)saveEditedFile).EndInit();
            ((System.ComponentModel.ISupportInitialize)copyBtn).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }






        #endregion

        private Panel panel1;
        private PictureBox downalodTextFileIcon;
        private PictureBox startCamScanIcon;
        private TextBox QrFileTextBox;
        private Panel qrScanWindowPanel;
        private PictureBox loadingGif;
        private PictureBox closewindowIcon;
        private Panel resizePanel;
        private PictureBox minusIcon;
        private PictureBox zoomIcon;
        private Panel CameraViewPanel;
        private PictureBox chooseDevice;
        private ComboBox comboBoxSelectCam;
        private PictureBox cleanText;
        private PictureBox folderizeButton;
        private PictureBox addNewTextFile;
        private FlowLayoutPanel textFilesShow;
        private Panel addFilePanel2;
        private Button createFile;
        private TextBox fileNameBox;
        private PictureBox closeAddFile;
        private Label addFileTitel;
        private Panel allcontant_FolderPanel;
        private PictureBox CloseFolderAddIco;
        private PictureBox CreatFolderButton;
        private Panel contant_MakeFolderPanel;
        private Label Password;
        private Label FolderDescription;
        private Label folderName;
        private TextBox passwordTextBox;
        private TextBox descriptionTextBox;
        private TextBox fNameTextBox;
        private Label fpsLabel;
        private PictureBox saveEditedFile;
        private PictureBox copyBtn;
    }
}
