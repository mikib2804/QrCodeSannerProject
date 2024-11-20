
using System;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing.Aztec.Internal;
using ZXing.Windows.Compatibility;
namespace QRCodeApp
{
    public partial class QrRecognitionView : UserControl
    {
        private FilterInfoCollection videoDevices;
        private VideoCaptureDevice videoSource = null;
        List<int> idArr = new List<int>();
        List<string> fileNamesArr = new List<string>();
        private bool DeviceExist = false;
        private string tetxFromQr = "";
        Control flowLayoutPanel;
        List<string> TextList = new List<string>();
        private System.Windows.Forms.Timer timer;
        private int counter = 0;
        bool CancellationRequested = false;
        private SemaphoreSlim _semaphore;
        private int _maxConcurrency = 4;
        List<int> pastedIdQrArr = new List<int>();
        private Stopwatch stopwatch = new Stopwatch();
        private int frameCount = 0;
        private double fps = 0;
        private float zoomFactor = 1.0f;
        private int curentFIle = 0;
        Logger logger = new Logger();
        public QrRecognitionView(Control flowLayoutPanel)
        {
            this.flowLayoutPanel = flowLayoutPanel;
            InitializeComponent();
            ClickAnimation(downalodTextFileIcon);
            ClickAnimation(startCamScanIcon);
            ClickAnimation(zoomIcon);
            ClickAnimation(minusIcon);
            ClickAnimation(closewindowIcon);
            ClickAnimation(cleanText);
            ClickAnimation(chooseDevice);
            ClickAnimation(loadingGif);
            ClickAnimation(folderizeButton);
            ClickAnimation(addNewTextFile);
            ClickAnimation(copyBtn);
            ClickAnimation(saveEditedFile);
            ClickAnimation(CreatFolderButton);
            roundedCorner(addFilePanel2);
            roundedCorner(CameraViewPanel);
            roundedCorner(textFilesShow);
            roundedCorner(qrScanWindowPanel);
            roundedCorner(resizePanel);
            roundedCorner(contant_MakeFolderPanel);
            roundedCorner(allcontant_FolderPanel);
            roundedCorner(QrFileTextBox);
            stopwatch.Start();
            getCamList();
            //var timer = new System.Windows.Forms.Timer()
            //{
            //    Interval = 5000 //ms
            //};

            //timer.Tick += Timer_Tick;

            _semaphore = new SemaphoreSlim(_maxConcurrency);
            //timer = new System.Windows.Forms.Timer();
            //timer.Interval = 2; 



        }
        private bool AreImagesEqual(Image img1, Image img2)
        {
            if (img1 == null || img2 == null)
                return false;

            using (var ms1 = new MemoryStream())
            using (var ms2 = new MemoryStream())
            {
                img1.Save(ms1, System.Drawing.Imaging.ImageFormat.Png);
                img2.Save(ms2, System.Drawing.Imaging.ImageFormat.Png);

                byte[] img1Bytes = ms1.ToArray();
                byte[] img2Bytes = ms2.ToArray();

                return img1Bytes.SequenceEqual(img2Bytes);
            }
        }
        public async void Timer_Tick(object sender, EventArgs e)
        {
            Console.WriteLine(loadingGif.Image);
            if (loadingGif.Image == null) { return; }
            if (AreImagesEqual(loadingGif.Image, Properties.Resources._checked))
            {
                loadingGif.Image = Properties.Resources.loading_7528_256;
            }
        }
        private void InitializeCamera()
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count > 0)
            {
                //videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
                if (comboBoxSelectCam.SelectedIndex == -1)
                {
                    videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
                }
                else
                {
                    videoSource = new VideoCaptureDevice(videoDevices[comboBoxSelectCam.SelectedIndex].MonikerString);

                }
                videoSource.NewFrame += new NewFrameEventHandler(VideoSource_NewFrame);

                videoSource.Start();
            }
            else
            {
                logger.Log("No video sources found.");
                MessageBox.Show("No video sources found.");
            }
        }
        private void comboBoxSelectCam_SelectedIndexChanged(object sender, EventArgs e)
        {
            //getCamList();

            string selectedItem = comboBoxSelectCam.SelectedItem?.ToString();
            int selectedIndex = comboBoxSelectCam.SelectedIndex;
            CloseVideoSource();
            this.videoSource = new VideoCaptureDevice(videoDevices[comboBoxSelectCam.SelectedIndex].MonikerString);
            videoSource.NewFrame += new NewFrameEventHandler(VideoSource_NewFrame);
            videoSource.Start();

        }

        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            //Bitmap frame = (Bitmap)eventArgs.Frame.Clone();
            Bitmap frame = new Bitmap(eventArgs.Frame, new Size(640, 480));
            //Task.Run(() => decode_QRtag(frame));
            frameCount++;

            // Calculate FPS every second
            if (stopwatch.ElapsedMilliseconds >= 1000)
            {
                fps = frameCount / (stopwatch.ElapsedMilliseconds / 1000.0);
                frameCount = 0;
                stopwatch.Restart();

                // Display the FPS
                fpsLabel.Invoke((MethodInvoker)delegate
                {
                    fpsLabel.Text = $"FPS: {fps:F1}";


                });
            }
            int width = (int)(frame.Width * zoomFactor);
            int height = (int)(frame.Height * zoomFactor);
            CameraViewPanel.BackColor = Color.Transparent;
            CameraViewPanel.BackgroundImage = frame.Clone(new Rectangle(0, 0, width, height), frame.PixelFormat);
            CameraViewPanel.BackgroundImageLayout = ImageLayout.Stretch;
            //Size newSize = new Size((int)(width * zoomFactor), (int)(height * zoomFactor));
            //Bitmap bmp = new Bitmap(copyBit, newSize);

            ProcessFrame(frame);

        }
        private bool exists(int number, List<int> listDataid)
        {
            if (listDataid.IndexOf(number) != -1) { return true; }
            listDataid.Add(number);
            return false;
        }
        private string[] CheckIsCorrect_Qr(string qrText)
        {
            string[] values = new string[2];
            int idStartIndex = qrText.IndexOf("[id:") + 4;
            int idEndIndex = qrText.IndexOf(",hashing:");
            int hashingStartIndex = qrText.IndexOf("hashing:") + 8;
            int hashingEndIndex = qrText.IndexOf("]", hashingStartIndex);
            if (idStartIndex >= 4 && idEndIndex > idStartIndex && hashingStartIndex >= 8 && hashingEndIndex > hashingStartIndex)
            {

                values[0] = qrText.Substring(idStartIndex, idEndIndex - idStartIndex);
                //if (exists(int.Parse(values[0]), idArr)) { return Array.Empty<string>(); }
                values[1] = qrText.Substring(hashingStartIndex, hashingEndIndex - hashingStartIndex);

            }

            return values;
        }
        private string removeData(string qrText)
        {
            int idStartIndex = qrText.IndexOf("[id:") + 4;
            int idEndIndex = qrText.IndexOf(",hashing:");
            int hashingStartIndex = qrText.IndexOf("hashing:") + 8;
            int hashingEndIndex = qrText.IndexOf("]", hashingStartIndex) + 1; // Include the closing bracket

            // Remove the extracted parts, starting from the end
            qrText = qrText.Remove(hashingStartIndex - 8, hashingEndIndex - (hashingStartIndex - 8)); // Remove "hashing:<value>]"
            qrText = qrText.Remove(idStartIndex - 4, idEndIndex - (idStartIndex - 4) + 1); // Rem
            return qrText;
        }
        private async void decode_QRtag(Bitmap frame)
        {
            try
            {
                if (frame == null) return;
                BarcodeReader reader = new BarcodeReader
                {
                    AutoRotate = true,
                    TryInverted = true
                };

                var result = reader.Decode(frame);

                if (result != null)
                {
                    string decoded = result.Text.Trim();
                    string[] data = CheckIsCorrect_Qr(decoded);

                    if (data.Length < 1 || string.IsNullOrEmpty(data[0]))
                    {
                        logger.Log("string Is Null Or Empty");
                        return;

                    }
                    bool existId = exists(Int32.Parse(data[0]), pastedIdQrArr);
                    decoded = removeData(decoded);
                    if (data[1] != "QRH_SQr108" || existId == true)
                    {
                        //MessageBox.Show($"error in the qr recognition {result} ");
                        logger.Log("error in the qr recognition qr data problem");
                        return;
                    }

                    this.tetxFromQr = decoded;
                    QrFileTextBox.Invoke((MethodInvoker)delegate
                    {
                        QrFileTextBox.AppendText(decoded);
                        loadingGif.Image = Properties.Resources._checked;
                        //timer.Tick += Timer_Tick;

                    });
                    Task task = Task.Run(() => ReplaseDetection());
                    await task;
                }

            }
            catch (Exception e)
            {
                //replace with logg to file
                logger.Log($"error in the qr recognition ");
                MessageBox.Show($"error in the qr recognition ");
            }

        }
        //need to check if its makes problems in memory allocation
        private void ReplaseDetection()
        {

            Thread.Sleep(1000);
            loadingGif.Image = Properties.Resources.loading_7528_256;
            return;
        }
        public void ProcessFrame(Bitmap frame)
        {
            _ = Task.Run(async () =>
            {
                await _semaphore.WaitAsync();
                try
                {
                    await DecodeFrameAsync(frame);
                }
                catch
                {
                    logger.Log("semaphore certation error");
                }
                finally
                {
                    _semaphore.Release();
                }
            });
        }
        private Task DecodeFrameAsync(Bitmap frame)
        {
            return Task.Run(() =>
            {
                decode_QRtag(frame);
                Thread.Sleep(10);
                return;
            });
        }



        private void CloseVideoSource()
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();  
                videoSource.WaitForStop();   
                videoSource = null;          
            }
            if (CameraViewPanel.BackgroundImage != null)
            {
                CameraViewPanel.BackgroundImage.Dispose();
                CameraViewPanel.BackgroundImage = null;
            }


        }

        // Stop the video source if it's running
        //protected override void OnHandleDestroyed(EventArgs e)
        //{
        //    if (videoSource != null && videoSource.IsRunning)
        //    {
        //        videoSource.SignalToStop();
        //        videoSource.WaitForStop();
        //    }
        //    base.OnHandleDestroyed(e);
        //}
        private void ClickAnimation(Control programLayout)
        {
            Size originalSize = programLayout.Size;
            Point originalLocation = programLayout.Location;
            programLayout.MouseDown += (s, e) =>
            {
                programLayout.Size = new Size((int)(originalSize.Width * 0.9), (int)(originalSize.Height * 0.9));
                programLayout.Location = new Point(originalLocation.X + (originalSize.Width - programLayout.Width) / 2,
                                                originalLocation.Y + (originalSize.Height - programLayout.Height) / 2);
            };
            programLayout.MouseUp += (s, e) =>
            {
                programLayout.Size = originalSize;
                programLayout.Location = originalLocation;
            };
        }
        //public delegate void MyDelegate(Control message,Rectangle rect);
        private void roundedCorner(Control myControl)
        {
            myControl.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(myControl.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(myControl.Width - radius, myControl.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, myControl.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                myControl.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; // Smooth the drawing
            };
        }
        private void getCamList()
        {
            try
            {
                videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (comboBoxSelectCam != null)
                {
                    comboBoxSelectCam.Items.Clear();
                }
                if (videoDevices.Count == 0)
                    throw new ApplicationException();

                DeviceExist = true;
                foreach (FilterInfo device in videoDevices)
                {
                    comboBoxSelectCam.Items.Add(device.Name);
                }
            }
            catch (ApplicationException)
            {
                DeviceExist = false;
                logger.Log("No capture device on your system");
                comboBoxSelectCam.Items.Add("No capture device on your system");
            }
        }
        private void DrawingPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Pen pen = new Pen(Color.DarkGray, 5); // Black pen with width of 2 
            Rectangle rect = new Rectangle(110, 70, 260, 230); // (x, y, width, height)
            g.DrawRectangle(pen, rect);

            Graphics gd = e.Graphics;
            Pen dottedPen = new Pen(Color.Gray, 2); // Set pen color and width
            dottedPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dot; // Set the pen style to dotted

            Rectangle rectd = new Rectangle(120, 80, 240, 210); // Define the rectangle (x, y, width, height)
            gd.DrawRectangle(dottedPen, rectd);
        }
        private void StartCamScanIcon_Click(object sender, EventArgs e)
        {
            if (qrScanWindowPanel.Visible == true)
            {
                qrScanWindowPanel.Visible = false;
                CloseVideoSource();
            }
            else {
                InitializeCamera();
                qrScanWindowPanel.Visible = true  ;


            }
        }
        private void closewindowIcon_Click(object sender, EventArgs e)
        {
            qrScanWindowPanel.Visible = false;
            CloseVideoSource();
        }
        private void DownalodTextFileIcon_Click(object sender, EventArgs e)
        {
            try
            {
                if (QrFileTextBox.Text != "")
                {
                    int spaceIndex = QrFileTextBox.Text.IndexOf(' ');
                    string firstWord = "";
                    if (spaceIndex > 0)
                    {
                        firstWord = QrFileTextBox.Text.Substring(0, spaceIndex);
                    }
                    else
                    {
                        Random random = new Random();
                        firstWord = random.Next(1, 220).ToString();

                    }
                    string fileName = $"{firstWord}File.txt";
                    string downloadsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                    string filePath = Path.Combine(downloadsFolder, fileName);
                    File.WriteAllText(filePath, QrFileTextBox.Text);
                    MessageBox.Show($"File saved to: {filePath}");
                }
                else
                {
                    logger.Log("Exception: empty string \n No string to show");
                    MessageBox.Show($"Exception: empty string \n No string to show");
                }

            }
            catch (Exception er)
            {
                logger.Log($"Exception: {er.Message}");
                MessageBox.Show($"Exception: {er.Message}");
            }
        }
        private void cleanText_empty(object sender, EventArgs e)
        {
            pastedIdQrArr.Clear();
            QrFileTextBox.ResetText();
        }
        private void ChooseDevice_Click(object sender, EventArgs e)
        {
            getCamList();
            comboBoxSelectCam.Visible = !comboBoxSelectCam.Visible;
        }
        private bool CheckCorrectFileName()
        {

            if (fileNameBox.Text.Length < 5 || fileNameBox.Text == "" || fileNameBox.Text.Length > 10)
            {
                return false;
            }
            fileNameBox.Text = fileNameBox.Text.Replace(" ", "_");
            return true;
        }
        private void CreateFile_Click(object sender, EventArgs e)
        {

            if (CheckCorrectFileName())
            {


                FlowLayoutPanel fileDisplayPanel = new System.Windows.Forms.FlowLayoutPanel
                {
                    Size = new System.Drawing.Size(80, 28),
                    BackColor = System.Drawing.Color.LightGray,
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = counter,
                    Cursor = Cursors.Hand,

                };
                roundedCorner(fileDisplayPanel);
                PictureBox removeFile = new PictureBox()
                {
                    Size = new System.Drawing.Size(10, 10),
                    Image = Properties.Resources.close1,
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Cursor = Cursors.Hand,

                };
                Panel fileBtn = new Panel
                {
                    Text = $"{fileNameBox.Text}",
                    Size = new System.Drawing.Size(55, 27),
                    ForeColor = System.Drawing.Color.Black,
                    Cursor = Cursors.Hand,

                };
                Label label1 = new Label
                {
                    Text = $"{fileNameBox.Text}",
                    AutoSize = true,


                };

                fileBtn.Controls.Add(label1);
                fileDisplayPanel.Controls.Add(fileBtn);

                fileDisplayPanel.Controls.Add(removeFile);

                counter++;
                fileDisplayPanel.Click += (sender, e) => FileBtn_Click(sender, e, (int)fileDisplayPanel.Tag);
                fileBtn.Click += (sender, e) => FileBtn_Click(sender, e, (int)fileDisplayPanel.Tag);
                label1.Click += (sender, e) => FileBtn_Click(sender, e, (int)fileDisplayPanel.Tag);

                TextList.Add(QrFileTextBox.Text);
                fileNamesArr.Add(label1.Text);
                textFilesShow.Controls.Add(fileDisplayPanel);
                QrFileTextBox.Text = "";
                fileNameBox.Text = "";
                removeFile.Click += (sender, e) => RemoveFile_Click(sender, e, (int)fileDisplayPanel.Tag, textFilesShow, fileDisplayPanel, textFilesShow.Controls);

            }
            else
            {
                logger.Log("file name Invalid ");
                MessageBox.Show("file name Invalid ");
            }

        }
        private void FixTagNumberArray(Control.ControlCollection controls, Control control)
        {
            int index = controls.IndexOf(control);
            int count = 0;
            foreach (Control ctrl in controls)
            {
                if (count > index)
                {
                    ctrl.Tag = (int)ctrl.Tag - 1;
                }
                count++;
            }

        }
        private void RemoveFile_Click(object? sender, EventArgs e, int index, FlowLayoutPanel textFilesShow, FlowLayoutPanel fileDisplayPanel, Control.ControlCollection controls)
        {
            FixTagNumberArray(controls, fileDisplayPanel);
            textFilesShow.Controls.Remove(fileDisplayPanel);
            this.TextList.Remove(this.TextList[index]);
            this.fileNamesArr.Remove(this.fileNamesArr[index]);
            counter--;
            //this.idArr.Remove(this.idArr[index-1]);
        }

        private void FileBtn_Click(object? sender, EventArgs e, int indexp)
        {
            if (indexp >= 0 && indexp <= TextList.Count)
            {
                this.curentFIle = indexp;
                if (indexp - 1 < 0) { QrFileTextBox.Text = TextList[indexp]; }
                else
                {
                    QrFileTextBox.Text = TextList[indexp];
                }
            }
            else
            {
                logger.Log("Invalid index.");
                MessageBox.Show("Invalid index.");
            }
        }
        private void SaveEditedFile_Click(object sender, EventArgs e)
        {
            if (this.curentFIle >= 0 && this.curentFIle <= TextList.Count && TextList.Count > 0 && QrFileTextBox.Text != "")
            {
                TextList[this.curentFIle] = QrFileTextBox.Text;
            }
        }


        private void AddNewTextFile_Click(object sender, EventArgs e)
        {
            addFilePanel2.Visible = !addFilePanel2.Visible;
            fileNameBox.ResetText();
        }

        private void CloseAddFile_Click(object sender, EventArgs e)
        {
            addFilePanel2.Visible = !addFilePanel2.Visible;
            fileNameBox.ResetText();

        }


        private void comboBoxSelectCam_Select(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }


        private void zoomIcon_Click(object sender, EventArgs e)
        {
            zoomFactor = Math.Max(0.1f, zoomFactor - 0.1f);
            CameraViewPanel.AutoScrollPosition = new Point(200, 10 * (int)zoomFactor);

            Invalidate();
        }
        private void MinusIcon_Click(object sender, EventArgs e)
        {
            if (zoomFactor < 1.0f)
            {
                zoomFactor += 0.1f;

                Invalidate();
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void QrRecognitionView_Load(object sender, EventArgs e)
        {

        }

        private void qrScanWindowPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void folderizeButton_Click(object sender, EventArgs e)
        {
            allcontant_FolderPanel.Visible = !allcontant_FolderPanel.Visible;

        }
        private void CloseFolderAddIco_Click(object sender, EventArgs e)
        {
            allcontant_FolderPanel.Visible = !allcontant_FolderPanel.Visible;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void CreatFolderButton_Click(object sender, EventArgs e)
        {
            //the password:Base_108$
            SubmitFolder submitFolder = new SubmitFolder(fNameTextBox.Text, descriptionTextBox.Text, passwordTextBox.Text, TextList, fileNamesArr);
            if (submitFolder.CheckAndSaveNewFolder())
            {
                MessageBox.Show("Saved successfully");
                return;
            }
            logger.Log("the content is not correct");
            MessageBox.Show("the content is not correct");



        }

        private void copyBtn_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(string.IsNullOrEmpty(QrFileTextBox.Text) ? " " : QrFileTextBox.Text);
            MessageBox.Show("content copied to clipboard!");

        }
    }
}
