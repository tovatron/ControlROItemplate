using RoiControllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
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
        public Form1()
        {
            InitializeComponent();
            this.CenterToParent();
            CheckForIllegalCrossThreadCalls = true;
        }

        private void button1_Click(object sender, EventArgs e)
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
            }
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
        private void button2_Click(object sender, EventArgs e)
        {
            AddShape(new URectangle2());
        }
        private void button3_Click(object sender, EventArgs e)
        {
            uImageWindow1.DetachShapeFormWindow();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            // Replace this line:
            // uImageWindow1.ShapeFigureList.SelectIndex = 1;

            // With this code to select the shape at index 1 (if it exists):
            if (uImageWindow1.ShapeFigureList != null && uImageWindow1.ShapeFigureList.Count > 1)
            {
                var shape = uImageWindow1.ShapeFigureList[1];
                shape.IsSelected = true;
                shape.ExecuteSelectedCallback();
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            string saveDirectory = @"E:\Picture";
            if (!Directory.Exists(saveDirectory))
            {
                Directory.CreateDirectory(saveDirectory);
            }
            List<Image> images = uImageWindow1.GetSelectedRegionImage();
            int index = 0;
            foreach (Image image in images)
            {
                string filePath = Path.Combine(saveDirectory, $"captured_region{index++}.bmp");
                image.Save(filePath, ImageFormat.Bmp);
            }
        }
        public void ShowImage(Image image)
        {
            string saveDirectory = @"E:\Picture";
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
