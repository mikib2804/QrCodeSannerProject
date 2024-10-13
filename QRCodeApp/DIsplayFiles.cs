using MyWinFormsApp;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QRCodeApp
{
    internal class DIsplayFiles
    {
        string[] items;
        public DIsplayFiles(string[] items)
        {
            this.items = items;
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
                //lab_label1.Text = "QR code generated successfully!";
                GetQRcode QRcodeobj = new GetQRcode(nameOfClickedFile, fileContent);
                QRcodeobj.createQrFromList();
            }
            else
            {
                MessageBox.Show("Sender is not a Label.");
            }
        }
        public void CreateFilesDisplay(FlowLayoutPanel mainGridPanel)
        {
            //    FlowLayoutPanel selectGridPanel = new FlowLayoutPanel
            //    {
            //        AutoScroll = true,
            //        Location = new Point(184, 0),
            //        Name = "flowLayoutPanelInner",
            //        Size = new Size(1000, 600),
            //        TabIndex = 2,
            //        FlowDirection = FlowDirection.TopDown,
            //        //BackColor = Color.Green,
            //    };
            //    mainGridPanel.Controls.Add(selectGridPanel);

            //    int counter = 400;
            //    foreach (var item in items)
            //    {
            //        counter += 400;
            //        Label label = new Label
            //        {
            //            BackColor = Color.LightGray,         // Background color
            //            ForeColor = Color.Black,         // Text color
            //            Cursor = Cursors.Hand,             // Set cursor to pointer (hand) on hover
            //            TextAlign = ContentAlignment.MiddleCenter, // Center the text
            //            Padding = new Padding(10),
            //            Text = item,
            //            AutoSize = true,
            //            Margin = new Padding(5),
            //            Anchor = AnchorStyles.None, // This allows it to move freely within the panel
            //        };
            //        label.Click += Label_Click;
            //        //label.Click += (s, e) => { MessageBox.Show($"You clicked: {item}"); };
            //        label.Cursor = Cursors.Hand;
            //        //.Point(x,y)
            //        //label.Location = new System.Drawing.Point(300, counter * 2);
            //        selectGridPanel.Controls.Add(label); //commented the sow of files 
            //    }
            //}
            FlowLayoutPanel selectGridPanel = new FlowLayoutPanel
            {
                AutoScroll = true,
                Anchor=AnchorStyles.None,
                Location = new Point(184, 0),
                Name = "flowLayoutPanelInner",
                Size = new Size(900, 600),
                TabIndex = 2,
                FlowDirection = FlowDirection.TopDown,
                //BackColor = Color.Green,
                //BackColor = Color.Transparent,
                BackColor = Color.SlateGray,

                Margin = new Padding(
                (mainGridPanel.ClientSize.Width - 1000) / 2,  // Horizontal center
                (mainGridPanel.ClientSize.Height - 600) / 2, // vertical center
                0,  // Right padding
                10  // Bottom padding
                ),
            };

            mainGridPanel.Controls.Add(selectGridPanel);

            CheckedListBox checkedListBox = new CheckedListBox();
            checkedListBox.FormattingEnabled = true;
            checkedListBox.Items.AddRange(items);
            checkedListBox.ForeColor = Color.Black;
            checkedListBox.BackColor = Color.LightGray;
            checkedListBox.BorderStyle = BorderStyle.FixedSingle;
            checkedListBox.BorderStyle = BorderStyle.None;
            checkedListBox.Margin = new Padding(
                (mainGridPanel.ClientSize.Width - 1200) / 2,  // Horizontal center
                (mainGridPanel.ClientSize.Height - 640) / 2, // vertical center
                0,  // Right padding
                10  // Bottom padding
                );
            // Set location and size
            checkedListBox.Location = new System.Drawing.Point(20, 20);
            checkedListBox.Size = new System.Drawing.Size(850, 400);
            
            selectGridPanel.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(selectGridPanel.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(selectGridPanel.Width - radius, selectGridPanel.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, selectGridPanel.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                selectGridPanel.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; // Smooth the drawing
            };

            //folderSelectPanel.Left = (mainGridPanel.Width - folderSelectPanel.Width) / 2; // Manually set horizontal center position
            ///
            //Button-btn_generateQRFromSelectedFiles
            ///
            selectGridPanel.Controls.Add(checkedListBox); //commented the sow of files
            Button btn_generateQRFromSelectedFiles = new Button();
            btn_generateQRFromSelectedFiles.Text = "Generate QR Folder";
            btn_generateQRFromSelectedFiles.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btn_generateQRFromSelectedFiles.Size = new Size(200, 50);
            btn_generateQRFromSelectedFiles.Location = new Point(100, 100);
            btn_generateQRFromSelectedFiles.Cursor = Cursors.Hand;
            btn_generateQRFromSelectedFiles.Margin = new Padding(
                (selectGridPanel.ClientSize.Width -110) / 2,  // Horizontal center
                (selectGridPanel.ClientSize.Height - 500) / 2, // vertical center
                0,  // Right padding
                10  // Bottom padding
                );

            // Apply color styles
            btn_generateQRFromSelectedFiles.BackColor = Color.FromArgb(56, 123, 199);
            btn_generateQRFromSelectedFiles.ForeColor = Color.White;

            // Remove default border and apply flat style
            btn_generateQRFromSelectedFiles.FlatStyle = FlatStyle.Flat;
            btn_generateQRFromSelectedFiles.FlatAppearance.BorderSize = 0;
            ///
            //make a generic function to do the rounded corners 
            ///
            btn_generateQRFromSelectedFiles.Paint += (s, e) =>
            {
                int radius = 20;
                GraphicsPath path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90); // Top-left corner
                path.AddArc(btn_generateQRFromSelectedFiles.Width - radius, 0, radius, radius, 270, 90); // Top-right corner
                path.AddArc(btn_generateQRFromSelectedFiles.Width - radius, btn_generateQRFromSelectedFiles.Height - radius, radius, radius, 0, 90); // Bottom-right corner
                path.AddArc(0, btn_generateQRFromSelectedFiles.Height - radius, radius, radius, 90, 90); // Bottom-left corner
                path.CloseAllFigures();
                btn_generateQRFromSelectedFiles.Region = new Region(path);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; // Smooth the drawing
            };
            selectGridPanel.Controls.Add(btn_generateQRFromSelectedFiles);
            //need to add a function to create from selected files a qr codes to selected folder

            btn_generateQRFromSelectedFiles.Click += (s, e) => {
                
                string message = "";
                foreach (string item in checkedListBox.CheckedItems)
                {
                    GetListOfFiles getListOfFiles = new GetListOfFiles();
                    string fileContent = getListOfFiles.GetFileContent(item);//gets the file content of the selected list
                    MessageBox.Show($"files that u selected converted Successfully: \n {fileContent}");
                    string itemSliced = Path.GetFileName(item);
                createQrFolderByFiles(itemSliced, fileContent);
                    message += item + "\n";
                    //Console.WriteLine(checkedListBox.CheckedItems[i]);
                }
                MessageBox.Show($"You clicked:\n {message}"); };

            // Add the CheckedListBox to the form
            //label.Click += (s, e) => { MessageBox.Show($"You clicked: {item}"); };
        }
        private void createQrFolderByFiles(string nameOfClickedFile, string fileContent)
        {
            
            GetQRcode QRcodeobj = new GetQRcode(nameOfClickedFile, fileContent);
            QRcodeobj.createQrFromList();


        }

    }
   }
