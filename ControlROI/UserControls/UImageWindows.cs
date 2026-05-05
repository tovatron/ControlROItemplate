using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;
using System.Linq;
using System.Diagnostics;
using System;
using RoiControllers;
using System.Drawing.Drawing2D;

namespace UserControls
{
    public partial class UImageWindow : UImage
    {
        #region Fields|Properties
        #region Fields
        private int nextId = 0;             // Shape ID
        private ShapeType ShapeType;        // Shape type
        private ShapeBase _currentShape;    // Current shape graphic
        private ShapeOperateMode _shapeOperateMode;   // Current shape operation mode
        private List<ShapeBase> shapeFigureList;      // Shape graphic list
        #endregion

        #region Properties
        /// <summary> Shape list </summary>
        [Category("UserDefine")]
        [Description("Shape graphic list")]
        public List<ShapeBase> ShapeFigureList { get => shapeFigureList; }

        /// <summary> Shape drawing mode </summary>
        [Category("UserDefine")]
        [Description("Shape drawing mode")]
        public ShapeOperateMode ShapeOperateMode
        {
            get => _shapeOperateMode;
            set => _shapeOperateMode = value;
        }
        #endregion
        #endregion

        #region Constructor
        public UImageWindow()
        {
            DoubleBuffered = true;
            shapeFigureList = new List<ShapeBase>();
            ImagePositionChanged += OnImagePosition;
        }
        private void OnImagePosition(PointF pointF)
        {
            Debug.WriteLine($"{pointF}");
        }
        #endregion

        #region Additional Methods
        /// <summary> Attach the specified shape graphic to the window </summary>
        public void AttachShapeToWindow(ShapeBase shape)
        {
            shape.ExecuteAttachCallback();
            AddShape(shape);
            this.Invalidate();
        }
        /// <summary> Remove the specified shape graphic from the window </summary>
        public void DetachShapeFormWindow(ShapeBase shape)
        {
            ShapeBase result = shapeFigureList.FirstOrDefault(obj => obj.Name.Equals(shape.Name));
            if (result != null)
            {
                shape.ExecuteDetachCallback();
                shapeFigureList.Remove(shape);
                this.Invalidate();
            }
        }
        /// <summary> Remove the selected shape graphic from the window </summary>
        public void DetachShapeFormWindow()
        {
            if (_currentShape != null)
            {
                ShapeBase result = shapeFigureList.FirstOrDefault(obj => obj.Name.Equals(_currentShape.Name));
                if (result != null)
                {
                    result.ExecuteDetachCallback();
                    shapeFigureList.Remove(result);
                    this.Invalidate();
                }
            }
        }
        #endregion

        #region Region Extraction
        /// <summary> Get the selected region images: determined by region type </summary>
        public List<System.Drawing.Image> GetSelectedRegionImage()
        {
            List<System.Drawing.Image> imageList = new List<System.Drawing.Image>();
            foreach (ShapeBase shape in ShapeFigureList)
            {
                switch (shape.Type)
                {
                    case ShapeType.Rectangle:
                        imageList.Add(GetSelectedImageRegion(shape));
                        break;
                    case ShapeType.Rectangle2:
                        imageList.Add(GetSelectedImageRegionWithAngle(shape));
                        break;
                    case ShapeType.Circle:
                        imageList.Add(GetSelectedImageRegionCircle(shape));
                        break;
                    case ShapeType.Ellipse:
                        break;
                    case ShapeType.Polygon:
                        break;
                    case ShapeType.None:
                        break;
                    default:
                        break;
                }
            }
            return imageList;
        }

        /// <summary> Get the selected region image: determined by region type </summary>
        public Image GetSelectedRegionImage(ShapeBase shape)
        {
            switch (shape.Type)
            {
                case ShapeType.Rectangle:
                    return GetSelectedImageRegion(shape);
                case ShapeType.Rectangle2:
                    return GetSelectedImageRegionWithAngle(shape);
                case ShapeType.Circle:
                    return GetSelectedImageRegionCircle(shape);
                case ShapeType.Ellipse:
                    break;
                case ShapeType.Polygon:
                    break;
                case ShapeType.None:
                    break;
                default:
                    break;
            }
            return null;
        }
        /// <summary> Get the selected image region: rectangular region </summary>
        public Image GetSelectedImageRegion(ShapeBase shape)
        {
            if (Image == null) return null;
            RectangleF imageRegion = new RectangleF(0, 0, Image.Width, Image.Height);
            RectangleF intersect = RectangleF.Intersect(shape.Region, imageRegion);
            if (intersect.IsEmpty) return null;
            // Create target bitmap and draw the selected region
            Bitmap result = new Bitmap((int)intersect.Width, (int)intersect.Height);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.DrawImage(Image, new Rectangle(0, 0, result.Width, result.Height), intersect, GraphicsUnit.Pixel);
            }
            return result;
        }
        /// <summary> Get the selected image region: rotated rectangle region </summary>
        public Image GetSelectedImageRegionWithAngle(ShapeBase shape)
        {
            if (Image == null) return null;
            PointF[] points = GetRectangleCorners(shape.Region, shape.Angle);
            return GetFittingRegionImage(Image, points);
        }
        /// <summary> Get the selected image region: circular region </summary>
        public Image GetSelectedImageRegionCircle(ShapeBase shape)
        {
            if (Image == null) return null;
            RectangleF imageRegion = new RectangleF(0, 0, Image.Width, Image.Height);
            RectangleF intersect = RectangleF.Intersect(shape.Region, imageRegion);
            if (intersect.IsEmpty) return null;
            // Determine the radius of the circle (half of the shorter side of the rectangle)
            float radius = Math.Min(intersect.Width, intersect.Height) / 2;
            int diameter = (int)(radius * 2);
            // Calculate the center of the circle in the original image
            PointF center = new PointF(intersect.X + intersect.Width / 2, intersect.Y + intersect.Height / 2);
            // Create target bitmap
            Bitmap result = new Bitmap(diameter, diameter);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, diameter, diameter);
                    g.SetClip(path);
                    // Calculate source rectangle (centered, extended by radius)
                    RectangleF srcRect = new RectangleF(center.X - radius, center.Y - radius, diameter, diameter);
                    // Ensure source rectangle is within image bounds
                    srcRect.Intersect(imageRegion);
                    // Draw image
                    g.DrawImage(Image, new Rectangle(0, 0, diameter, diameter), srcRect, GraphicsUnit.Pixel);
                }
            }
            return result;
        }
        /// <summary> Get all selected regions </summary>
        public List<RectangleF> GetAllSelectedRegion()
        {
            List<RectangleF> intersections = new List<RectangleF>();
            RectangleF imageBounds = new RectangleF(0, 0, Image.Width, Image.Height);
            foreach (ShapeBase shape in shapeFigureList)
            {
                if (!shape.IsInterest) continue;
                RectangleF rect = RectangleF.Empty;
                switch (shape.Type)
                {
                    case ShapeType.Polygon:
                        break;
                    case ShapeType.Rectangle:
                        rect = shape.Region;
                        break;
                    case ShapeType.Rectangle2:
                        PointF[] pointFs = GetRectangleCorners(shape.Region, shape.Angle);
                        rect = GetBounds(Image, Array.ConvertAll(pointFs, p => Point.Round(p)));
                        break;
                    case ShapeType.Circle:
                        rect = shape.Region;
                        break;
                }
                RectangleF intersect = RectangleF.Intersect(rect, imageBounds);
                if (!intersect.IsEmpty)
                {
                    intersections.Add(intersect);
                }
            }
            return intersections;
        }
        /// <summary> Get rectangle corners </summary>
        public PointF[] GetRectangleCorners(RectangleF rect, float angle)
        {
            PointF center = new PointF(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
            return ShapeBase.GetRotatedRectangleCorners(center, rect.Width, rect.Height, angle);
        }
        /// <summary> Get image data, fit region by input points, get intersection with image </summary>
        public Image GetFittingRegionImage(Image image, PointF[] _points)
        {
            if (image == null) return null;
            // Create target bitmap (minimum bounding rectangle of quadrilateral)
            Rectangle bounds = GetBounds(image, Array.ConvertAll(_points, p => Point.Round(p)));
            Bitmap result = new Bitmap(bounds.Width, bounds.Height);
            using (Graphics g = Graphics.FromImage(result))
            {
                // Set high quality drawing
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                // Define source quadrilateral and target rectangle
                PointF[] destPoints = new PointF[3]
                {
                        new PointF(0, 0),new PointF(bounds.Width, 0),new PointF(0, bounds.Height)
                };
                // Calculate relative coordinates of source quadrilateral (relative to bounding rectangle)
                PointF[] srcPoints = new PointF[4];
                for (int i = 0; i < 4; i++)
                {
                    srcPoints[i] = new PointF(_points[i].X - bounds.X, _points[i].Y - bounds.Y);
                }
                // Use GraphicsPath and texture brush to draw quadrilateral region
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddPolygon(srcPoints);
                    using (TextureBrush brush = new TextureBrush(image))
                    {
                        // Adjust brush transform matrix to match quadrilateral
                        Matrix matrix = new Matrix();
                        matrix.Translate(-bounds.X, -bounds.Y);
                        brush.Transform = matrix;
                        g.FillPath(brush, path);
                    }
                }
            }
            return result;
        }
        /// <summary> Get minimum bounding rectangle </summary>
        private Rectangle GetBounds(Image image, Point[] _points)
        {
            if (image == null) return Rectangle.Empty;
            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;
            foreach (Point point in _points)
            {
                minX = Math.Min(minX, point.X);
                minY = Math.Min(minY, point.Y);
                maxX = Math.Max(maxX, point.X);
                maxY = Math.Max(maxY, point.Y);
            }
            // Ensure bounds are within image range
            minX = Math.Max(0, minX);
            minY = Math.Max(0, minY);
            maxX = Math.Min(image.Width, maxX);
            maxY = Math.Min(image.Height, maxY);
            return new Rectangle(minX, minY, maxX - minX, maxY - minY);
        }
        #endregion

        #region ROI Drawing Management
        /// <summary> Add shape to collection </summary>
        private void AddShape(ShapeBase shape)
        {
            // Remove all existing shapes
            ShapeFigureList.Clear();

            // Deselect all shapes (redundant after clear, but for safety)
            ShapeFigureList.ForEach(obj => obj.IsSelected = false);

            // Add the new shape
            ShapeFigureList.Add(shape);


            //int currentIndex = ShapeFigureList.Count;
            //ShapeFigureList.ForEach(obj => obj.IsSelected = false);
            //ShapeFigureList.Insert(currentIndex, shape);
            //currentIndex++;
            //Console.WriteLine("Index of added shape: " + ShapeFigureList.IndexOf(shape));


            //shape.Name = $"{nextId}";
            //shape.Description = $"{shape.Type}_{nextId}";
            //shape.Name = $"{currentIndex}";
            //shape.Description = $"{shape.Type}_{currentIndex}";
            shape.IsSelected = true;
            nextId++;
            _currentShape = shape;
            shape.Region = ImageConvertControlCoordinate(shape.Region);
        }
        /// <summary> Draw shape object of specified type </summary>
        public void DrawingShapeObject(ShapeType shape)
        {
            ShapeType = shape;
            ShapeOperateMode = ShapeOperateMode.Drawing;
        }
        /// <summary> Set current selected shape as interested|not interested </summary>
        public void SetCurrentShapeInterest()
        {
            if (_currentShape != null)
            {
                _currentShape.IsInterest = !_currentShape.IsInterest;
                this.Invalidate();
            }
        }
        /// <summary> Coordinate conversion: image->control </summary>
        public RectangleF ImageConvertControlCoordinate(RectangleF _imageRect, RectangleF rect)
        {
            return new RectangleF(
                 _imageRect.X + rect.X * _imageRect.Width / Image.Width,
                _imageRect.Y + rect.Y * _imageRect.Height / Image.Height,
                (rect.Width * _imageRect.Width / Image.Width),
                rect.Height * _imageRect.Height / Image.Height);
        }
        /// <summary> Coordinate conversion: image->control </summary>
        public RectangleF ImageConvertControlCoordinate(RectangleF rect)
        {
            RectangleF imageRect = GetImageDisplayRectangle();
            return ImageConvertControlCoordinate(imageRect, rect);
        }
        #endregion

        #region Event Method Overrides
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Image == null) return;
            foreach (ShapeBase shape in ShapeFigureList)
            {
                shape.DrawShapeWithHandle(e.Graphics, ImageConvertControlCoordinate(shape.Region));
            }
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            IsScaledImage = false;
            if (Image == null) return;
            if (e.Button == MouseButtons.Left)
            {
                // Set selected state
                ShapeFigureList.FindAll(obj => obj.IsSelected = false);
                bool isSelected = false;
                RectangleF rectangleF;
                // Traverse ROIs, determine if mouse is in ROI region
                foreach (ShapeBase shape in ShapeFigureList)
                {
                    rectangleF = shape.Region;
                    shape.Region = ImageConvertControlCoordinate(rectangleF);
                    // Is mouse in rectangle region
                    if (shape.IsInRegion(e.Location))
                    {
                        Console.WriteLine("Index of added shape: " + ShapeFigureList.IndexOf(shape));
                        // In background
                        if (shape.IsInBackground(e.Location))
                            ShapeOperateMode = ShapeOperateMode.Move;
                        // In rotate handle
                        else if (shape.IsInRotateHandle(e.Location))
                        {
                            shape.IsRotating = true;
                            shape.LastLocation = e.Location;
                            ShapeOperateMode = ShapeOperateMode.Rotote;
                        }
                        // In handle
                        else
                        {
                            ShapeOperateMode = ShapeOperateMode.Resize;
                        }
                        LastDragPosition = e.Location;  // Record last position
                        isSelected = true;              // Selected
                        IsDragImage = false;            // Disable image drag
                        IsOperateImage = false;         // Disable image operation
                        _currentShape = shape;          // Set current selected shape
                        shape.LastLocation = e.Location;// Record last position
                        shape.IsSelected = true;        // Set as selected
                        shape.HandleType = shape.GetHandleType(e.Location);
                        shape.Region = rectangleF;  // Restore original shape region
                        shape.ExecuteSelectedCallback();    // Execute selected callback
                        break;
                    }
                    shape.Region = rectangleF;
                }
                if (!isSelected) _currentShape = null;
                else
                {
                    this.Invalidate();
                    return;
                }
            }
            base.OnMouseDown(e);
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            IsDragImage = false;
            IsScaledImage = false;
            IsOperateImage = false;
            if (Image == null) return;
            ShapeOperateMode = ShapeOperateMode.None;   // Shape operation mode     
            this.Cursor = Cursors.Default;              // Default cursor
                                                        // Cancel rotation
            if (_currentShape != null) _currentShape.IsRotating = false;
            // All handle types None
            shapeFigureList.ForEach(shape => shape.HandleType = ShapeHandleType.None);
            this.Invalidate();
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (Image == null) return;
            base.OnMouseMove(e);
            RectangleF rectangleF;
            PointF pointF = PointF.Empty;
            if (!IsOperateImage && !IsDragImage)
            {
                if (_currentShape != null)
                {
                    // If operating, redraw and return
                    switch (ShapeOperateMode)
                    {
                        case ShapeOperateMode.Move:
                            rectangleF = GetImageDisplayRectangle();
                            pointF.X = (e.X - LastDragPosition.X) * Image.Width / rectangleF.Width;
                            pointF.Y = (e.Y - LastDragPosition.Y) * Image.Height / rectangleF.Height;
                            LastDragPosition = e.Location;
                            _currentShape.Move(pointF, e.Location);
                            Invalidate();
                            return;
                        case ShapeOperateMode.Resize:
                            rectangleF = GetImageDisplayRectangle();
                            pointF.X = (e.X - LastDragPosition.X) * Image.Width / rectangleF.Width;
                            pointF.Y = (e.Y - LastDragPosition.Y) * Image.Height / rectangleF.Height;
                            LastDragPosition = e.Location;
                            _currentShape.Resize(pointF);
                            Invalidate();
                            return;
                        case ShapeOperateMode.Rotote:
                            _currentShape.Rotate(e.Location);
                            LastDragPosition = e.Location;
                            Invalidate();
                            return;
                    }
                }

                #region Show handle if in region
                // Is mouse in rectangle region: for showing handle
                bool isInRegion = false;
                foreach (ShapeBase shape in ShapeFigureList)
                {
                    rectangleF = shape.Region;
                    shape.Region = ImageConvertControlCoordinate(rectangleF);
                    if (shape.IsInRegion(e.Location))
                    {
                        this.Cursor = shape.GetSystemHandleType(e.Location);
                        isInRegion = true;
                        shape.Region = rectangleF;
                        break;
                    }
                    shape.Region = rectangleF;
                }
                if (!isInRegion) this.Cursor = Cursors.Default;
                #endregion
            }
            else
            {
                _currentShape = null;
                foreach (ShapeBase shape in ShapeFigureList)
                {
                    rectangleF = shape.Region;
                    shape.Region = ImageConvertControlCoordinate(rectangleF);
                    float dx = e.X - LastDragPosition.X;
                    float dy = e.Y - LastDragPosition.Y;
                    shape.Move(new PointF(dx, dy));
                    shape.Region = rectangleF;
                }
                Invalidate();
            }
        }
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            this.Invalidate();
            base.OnMouseWheel(e);
        }
        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
        }
        #endregion
    }
}
