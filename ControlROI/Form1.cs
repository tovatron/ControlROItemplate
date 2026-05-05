using ControlROI.Vision_Process;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using RoiControllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserControls;
using Image = System.Drawing.Image;

namespace ControlROI
{
    public partial class Form1 : Form
    {
        private string imgSource = string.Empty;
        private Mat imgraw = new Mat();
        private Mat imgROI = new Mat();
        private List<Imagedata> ImageData = new List<Imagedata>();
        public Form1()
        {
            InitializeComponent();
            this.CenterToParent();
            CheckForIllegalCrossThreadCalls = true;
        }
        private void LoadimageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.InitialDirectory = Environment.CurrentDirectory;
            if (File.Exists(imgSource))
                openFile.InitialDirectory = Path.GetDirectoryName(imgSource);
            openFile.Filter = "(Images type)|*.png;*.jpg;*.jpeg;*.bmp|(Png)|*.png";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                imgSource = openFile.FileName;
                uImageWindow1.Image = Image.FromFile(imgSource);
                Mat rawpic = Cv2.ImRead(imgSource, ImreadModes.Color);
                imgraw = rawpic.Clone();
            }
        }
        private void loadImagegrayModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.InitialDirectory = Environment.CurrentDirectory;
            if (File.Exists(imgSource))
                openFile.InitialDirectory = Path.GetDirectoryName(imgSource);
            openFile.Filter = "(Images type)|*.png;*.jpg;*.jpeg;*.bmp|(Png)|*.png";
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                imgSource = openFile.FileName;
                //Mat graypicture = new Mat();
                Mat grayscale = Cv2.ImRead(imgSource, ImreadModes.Grayscale);
                if (grayscale == null) return;
                Mat rawpic = Cv2.ImRead(imgSource, ImreadModes.Color);
                //Cv2.CvtColor(colorpicture, graypicture, ColorConversionCodes.BGR2GRAY);
                Bitmap display = BitmapConverter.ToBitmap(grayscale);
                uImageWindow1.Image = display;
                imgraw = rawpic.Clone();
            }

        }
        #region Message event
        private void PrintShapeData(ShapeBase shape)
        {
            double[] data;
            switch (shape.Type)
            {
                case ShapeType.Rectangle:
                    shape.GetTypeShape(shape.Type, out data);
                    UpdateMessage($"Type: {shape.Type},[X:{data[0]},Y:{data[1]},W:{data[2]},H:{data[3]}]");
                    return;
                case ShapeType.Rectangle2:
                    shape.GetTypeShape(shape.Type, out data);
                    UpdateMessage($"Type：{shape.Type},[X:{data[0]},Y:{data[1]},W:{data[2]},H:{data[3]},R:{data[4]}]");
                    return;
                case ShapeType.Circle:
                    shape.GetTypeShape(shape.Type, out data);
                    UpdateMessage($"Type：{shape.Type},[X:{data[0]},Y:{data[1]},Radio：{data[2]}]");
                    return;
                case ShapeType.Ellipse:
                    return;
                case ShapeType.Polygon:
                    return;
                case ShapeType.None:
                    return;
                default:
                    throw new ArgumentException("Unknown shape type");
            }
        }
        #endregion

        #region Message update
        private void UpdateMessage(string message)
        {

            richTextBox1.BeginInvoke(new Action(() =>
            {
                if (richTextBox1.Lines.Length > 1000) richTextBox1.Clear();
                if (richTextBox1.InvokeRequired)
                {
                    richTextBox1.BeginInvoke(new Action(() =>
                    {
                        richTextBox1.AppendText($"{message}{Environment.NewLine}");
                        richTextBox1.ScrollToCaret();
                    }));
                }
                else
                {
                    richTextBox1.AppendText($"{message}{Environment.NewLine}");
                    richTextBox1.ScrollToCaret();
                }
            }));
        }
        private void AddShape(ShapeBase shape)
        {
            if (shape == null) return;
            if (uImageWindow1.Image == null) return;
            shape.OnAttach(OnAttchROI);
            shape.OnSelected(OnSelectedROI);
            shape.OnMove(OnMoveROI);
            shape.OnResize(OnResizeROI);
            shape.OnRotate(OnROtateROI);
            uImageWindow1.AttachShapeToWindow(shape);
        }
        private void OnAttchROI(ShapeBase shape, PointF f)
        {
            UpdateMessage($"Shape added, {shape.Description} => {shape.Type}");
            PrintShapeData(shape);
        }
        private void OnMoveROI(ShapeBase shape, PointF f)
        {
            UpdateMessage($"Shape moved, {shape.Description} => {shape.Type}");
            PrintShapeData(shape);
        }
        private void OnResizeROI(ShapeBase shape, PointF f)
        {
            UpdateMessage($"Shape resized, {shape.Description} => {shape.Type}");
            PrintShapeData(shape);
        }
        private void OnROtateROI(ShapeBase shape, PointF f)
        {
            UpdateMessage($"Shape rotated, {shape.Description} => {shape.Type}");
            PrintShapeData(shape);
        }
        private void OnSelectedROI(ShapeBase shape, PointF f)
        {
            UpdateMessage($"Shape selected, {shape.Description} => {shape.Type}");
            PrintShapeData(shape);
        }




        #endregion


    }
}
