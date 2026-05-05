using OpenCvSharp;
using OpenCvSharp.Extensions;
using RoiControllers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserControls;

namespace ControlROI.Vision_Process
{
    public class ImageProcess
    {
        public void ProcessImageWithCanny(string imagePath, double lowThresh, double highThresh, out Bitmap imgCanny)
        {
            if (imagePath.Equals(""))
            {
                MessageBox.Show("Not found image path");
                imgCanny = null;
            }
            Mat colorPicture = Cv2.ImRead(imagePath, ImreadModes.Color);

            if (colorPicture.Empty())
            {
                MessageBox.Show("Error: Could not open or find the image at " + imagePath);
                imgCanny = null;
            }


            Mat grayPicture = new Mat();
            Cv2.CvtColor(colorPicture, grayPicture, ColorConversionCodes.BGR2GRAY);


            Mat blurredPicture = new Mat();
            Cv2.GaussianBlur(grayPicture, blurredPicture, new OpenCvSharp.Size(7, 7), 1.5);


            Mat cannyEdges = new Mat();

            Cv2.Canny(
                src: blurredPicture,
                edges: cannyEdges,
                threshold1: lowThresh,
                threshold2: highThresh,
                apertureSize: 3,
                L2gradient: false
            );

            imgCanny = BitmapConverter.ToBitmap(cannyEdges);
        }
        public void ProcessImageWithCannyMatimg(Mat img, double lowThresh, double highThresh, out Bitmap imgCanny,out Mat imgCannymat)
        {
            if (img.Empty())
            {
                MessageBox.Show("ROI image not found");
                imgCanny = null;
            }
            Mat colorPicture = img.Clone();

            if (colorPicture.Empty())
            {
                MessageBox.Show("Error: Could not open or find the image at ");
                imgCanny = null;
            }


            Mat grayPicture = new Mat();
            Cv2.CvtColor(colorPicture, grayPicture, ColorConversionCodes.BGR2GRAY);


            Mat blurredPicture = new Mat();
            Cv2.GaussianBlur(grayPicture, blurredPicture, new OpenCvSharp.Size(7, 7), 1.5);


            Mat cannyEdges = new Mat();

            Cv2.Canny(
                src: blurredPicture,
                edges: cannyEdges,
                threshold1: lowThresh,
                threshold2: highThresh,
                apertureSize: 3,
                L2gradient: false
            );

            imgCanny = BitmapConverter.ToBitmap(cannyEdges);
            imgCannymat = ConverBitmaptoMat(imgCanny);
        }

        public void ProcessImageWithCannyMatimg(Mat imginput, double lowThresh, double highThresh, out Bitmap imgCanny)
        {
            if (imginput.Empty())
            {
                MessageBox.Show("ROI image not found");
                imgCanny = null;
            }
            Mat colorPicture = imginput.Clone();

            if (colorPicture.Empty())
            {
                MessageBox.Show("Error: Could not open or find the image at ");
                imgCanny = null;
            }


            Mat grayPicture = new Mat();
            Cv2.CvtColor(colorPicture, grayPicture, ColorConversionCodes.BGR2GRAY);


            Mat blurredPicture = new Mat();
            Cv2.GaussianBlur(grayPicture, blurredPicture, new OpenCvSharp.Size(7, 7), 1.5);


            Mat cannyEdges = new Mat();

            Cv2.Canny(
                src: blurredPicture,
                edges: cannyEdges,
                threshold1: lowThresh,
                threshold2: highThresh,
                apertureSize: 3,
                L2gradient: false
            );

            imgCanny = BitmapConverter.ToBitmap(cannyEdges);
        }
        public Mat ConverBitmaptoMat(Bitmap bitmapimg)
        {
            Mat Bitmapimg = BitmapConverter.ToMat(bitmapimg);
            return Bitmapimg;
        }
        public void ShowImage(Image image, string savepath)
        {
            string saveDirectory = savepath;
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
            string filePath = Path.Combine(saveDirectory, "captured_region.bmp");
            image.Save(filePath, ImageFormat.Bmp);
            UImage uImage = new UImage();
            uImage.MaximumZoom = 36;
            Form form = new Form()
            {
                Width = uImage.Width + 200,
                Height = uImage.Height + 200,
                BackgroundImage = image,
                StartPosition = FormStartPosition.CenterScreen
            };
            uImage.Image = image;
            uImage.Dock = DockStyle.Fill;
            form.Controls.Add(uImage);
            form.Show();
        }
        public void Saveimage(string savepath, UImageWindow uimg, ComboBox combobox, out string ROIimgpath, out double X, out double Y)
        {
            if (uimg == null)
            {
                MessageBox.Show("Not found image to process");
            }
            if (!Directory.Exists(savepath))
            {
                Directory.CreateDirectory(savepath);
            }
            List<Image> images = uimg.GetSelectedRegionImage();
            ROIimgpath = string.Empty;
            X = 0;
            Y = 0;
            foreach (Image image in images)
            {
                ROIimgpath = Path.Combine(savepath, $"{combobox.Text}.bmp");
                image.Save(ROIimgpath, ImageFormat.Bmp);
            }
            if (uimg.ShapeFigureList != null)
            {
                var shape = uimg.ShapeFigureList[0];
                if (shape.IsSelected)
                {
                    X = shape.Location.X;
                    Y = shape.Location.Y;
                    Console.WriteLine($"X: {X}");
                    Console.WriteLine($"Y: {Y}");
                    shape.ExecuteDetachCallback();
                }
            }
            uimg.DetachShapeFormWindow();
        }
        public void HoughCircleProcess(Mat inputimg, Mat rawpic, int MinDist, int para1, int para2, int minRa, int maxRa)
        {

        }

        public void DrawCircle(CircleSegment[] circle, int X, int Y)
        {

        }
    }
}
