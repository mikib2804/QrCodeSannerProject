

using System.Windows.Forms;

namespace MyWinFormsApp
{

    public partial class FormMakeImgDisplay 
    {
        public FormMakeImgDisplay()
        {

        }
        public void LoadImages(FlowLayoutPanel flowLayoutPanel,Panel contentPanel)
        {
            contentPanel.Controls.Clear();

            // Clear any existing images

            // Specify the folder containing images
            string imageFolderPath = @"../../testQr/";//switch path to normal path
            if (!Directory.Exists(imageFolderPath))
            {
                Directory.CreateDirectory(imageFolderPath);
                Console.WriteLine($"Created directory: {imageFolderPath}");
            }
            // Check if the directory exists
            if (Directory.Exists(imageFolderPath))
            {
                // Get all image files from the folder (supports both .png and .jpg)
                string[] imageFiles = Directory.GetFiles(imageFolderPath, "*.png")
                                       .Concat(Directory.GetFiles(imageFolderPath, "*.jpg"))
                                       .ToArray();

                foreach (var imageFile in imageFiles)
                {
                    // Create a Panel to hold both the PictureBox and the Label
                    Panel localPanel = new Panel
                    {
                        Width = 400,   // Set width for the panel
                        Height = 440,  // Set height for the panel (extra height for the label)
                        Margin = new Padding(5) // Add some spacing between panels
                    };

                    // Create a PictureBox for each image
                    PictureBox pictureBox = new PictureBox
                    {
                        Image = Image.FromFile(imageFile),
                        SizeMode = PictureBoxSizeMode.StretchImage, // Stretch the image to fit the PictureBox
                        Width = 400, // Set width
                        Height = 400, // Set height
                        Dock = DockStyle.Top // Dock the image to the top of the panel
                    };

                    // Create and configure the Label for the title
                    Label titleLabel = new Label
                    {
                        Text = Path.GetFileName(imageFile), // Set the text as the image file name
                        TextAlign = ContentAlignment.MiddleCenter, // Center the text
                        Dock = DockStyle.Bottom, // Dock the label to the bottom of the panel
                        Font = new Font("Arial", 10, FontStyle.Regular), // Set font and size
                        Height = 30, // Set the height of the label
                        ForeColor = Color.Black // Set the font color
                    };

                    // Add the PictureBox and Label to the Panel
                    localPanel.Controls.Add(pictureBox);
                    localPanel.Controls.Add(titleLabel);

                    // Add the Panel to the FlowLayoutPanel
                    flowLayoutPanel.Controls.Add(localPanel);
                }
            }
            else
            {
                MessageBox.Show("The specified folder does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}