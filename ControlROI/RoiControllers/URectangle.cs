using System.Drawing;
using System.Windows.Forms;

namespace RoiControllers
{
    public class URectangle : ShapeBase
    {
        #region Fields|Properties
        #region Fields
        #endregion
        #region Properties
        public float X { get => _rectangleF.X; set => _rectangleF.X = value; }
        public float Y { get => _rectangleF.Y; set => _rectangleF.Y = value; }
        public PointF Point { get => new PointF(X, Y); set => _rectangleF.Location = value; }
        public float Width { get => _rectangleF.Width; set => _rectangleF.Width = value; }
        public float Height { get => _rectangleF.Height; set => _rectangleF.Height = value; }
        #endregion
        #endregion

        #region Constructors
        public URectangle() : base()
        {
            Type = ShapeType.Rectangle;
            Region = new RectangleF(0, 0, 100, 100); // Default size
        }
        public URectangle(float x, float y, float width, float height) : base()
        {
            Type = ShapeType.Rectangle;
            Region = new RectangleF(x, y, width, height);
        }
        #endregion

        #region Drawing Methods
        /// <summary> Draws the border of the region </summary>
        private void DrawBorder(Graphics graphics)
        {
            // Draw rectangle
            using (Pen pen = new Pen(BackColor, BorderWidth))
            {
                graphics.DrawRectangle(pen, Rectangle.Round(Region));
            }
        }
        /// <summary> Fills the rectangle region </summary>
        private void DrawRegion(Graphics graphics)
        {
            // Fill rectangle
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(Alpha, BackColor)))
            {
                graphics.FillRectangle(brush, Region);
            }
        }
        /// <summary>Draws all shape handles </summary>
        private void DrawHandles(Graphics graphics)
        {
            RectangleF rectangle = Region;
            // Four corner handles
            DrawHandle(graphics, rectangle.Left, rectangle.Top);       // Top left
            DrawHandle(graphics, rectangle.Right, rectangle.Top);      // Top right
            DrawHandle(graphics, rectangle.Left, rectangle.Bottom);    // Bottom left
            DrawHandle(graphics, rectangle.Right, rectangle.Bottom);   // Bottom right
                                                                       // Calculate midpoint positions
            float midX = rectangle.Left + rectangle.Width / 2;
            float midY = rectangle.Top + rectangle.Height / 2;
            // Four edge midpoints: left, right, top, bottom
            DrawHandle(graphics, rectangle.Left, midY);       // Left midpoint
            DrawHandle(graphics, rectangle.Right, midY);      // Right midpoint
            DrawHandle(graphics, midX, rectangle.Top);        // Top midpoint
            DrawHandle(graphics, midX, rectangle.Bottom);     // Bottom midpoint
        }
        /// <summary> Draws the center of the region </summary>
        private void DrawRegionCenter(Graphics graphics)
        {
            RectangleF rectangle = Region;
            // 1. Calculate rectangle center coordinates
            float centerX = rectangle.X + rectangle.Width / 2;
            float centerY = rectangle.Y + rectangle.Height / 2;
            // 2. Line half length (adaptive to rectangle size)
            float lineHalfLength = 3;
            // 3. Draw arrows
            using (Pen arrowPen = new Pen(BackColor, BorderWidth))
            {
                // 3.1 Horizontal line
                PointF left = new PointF(centerX - lineHalfLength, centerY);
                PointF right = new PointF(centerX + lineHalfLength, centerY);
                graphics.DrawLine(arrowPen, left, right);
                // 3.2 Vertical line
                PointF top = new PointF(centerX, centerY - lineHalfLength);
                PointF bottom = new PointF(centerX, centerY + lineHalfLength);
                graphics.DrawLine(arrowPen, top, bottom);
            }
        }
        /// <summary> Draws the shape's text description </summary>
        private void DrawDescription(Graphics graphics)
        {
            using (SolidBrush brush = new SolidBrush(Color.LightGreen))
            {
                Font descriptionFont = new Font("Arial", 9);
                SizeF maxTextSize = graphics.MeasureString(Description, descriptionFont);
                float x = X + Width / 2 - maxTextSize.Width / 2;
                float y = Y + Height / 2 - maxTextSize.Height;
                graphics.DrawString(Description, descriptionFont, brush, x, y);
            }
        }
        #endregion

        #region Abstract Method Overrides
        public override void Rotate(PointF point)
        {
            ExecuteRotateCallback();
        }
        public override void Move(PointF point)
        {
            X += point.X;
            Y += point.Y;
            LastLocation = point;
            ExecuteMoveCallback();
        }
        public override void Resize(PointF pointF)
        {
            RectangleF rect = Region;
            PointF point = new PointF(pointF.X, pointF.Y);
            switch (HandleType)
            {
                // Four edge midpoints
                case ShapeHandleType.Top:       // Top midpoint: adjust height (Y direction)
                    rect.Y += point.Y;
                    rect.Height = rect.Height - point.Y;
                    break;
                case ShapeHandleType.Bottom:    // Bottom midpoint: adjust height (Y direction)
                    rect.Height += point.Y;
                    break;
                case ShapeHandleType.Left:      // Left midpoint: adjust width (X direction)
                    rect.X += point.X;
                    rect.Width -= point.X;
                    break;
                case ShapeHandleType.Right:     // Right midpoint: adjust width (X direction)
                    rect.Width += point.X;
                    break;
                // Four corner handles
                case ShapeHandleType.TopLeft:   // Top left
                    rect.X += point.X;
                    rect.Y += point.Y;
                    rect.Width -= point.X;
                    rect.Height -= point.Y;
                    break;
                case ShapeHandleType.TopRight:  // Top right
                    rect.Y += point.Y;
                    rect.Width += point.X;
                    rect.Height -= point.Y;
                    break;
                case ShapeHandleType.BottomLeft:    // Bottom left
                    rect.X += point.X;
                    rect.Width -= point.X;
                    rect.Height += point.Y;
                    break;
                case ShapeHandleType.BottomRight:   // Bottom right: adjust width and height
                    rect.Width += point.X;
                    rect.Height += point.Y;
                    break;
            }
            if (rect.Width > 15 && rect.Height > 15)
            {
                Region = rect;
            }
            ExecuteResizeCallback();
        }
        public override void DrawShapeWithHandle(Graphics graphics)
        {
            // Not interested, draw directly
            if (!IsInterest)
            {
                // Save original color
                Color tempBackColor = BackColor;
                BackColor = InterestColor;
                // 1. Draw outline
                DrawBorder(graphics);
                // 2. Fill region
                DrawRegion(graphics);
                // 3. Draw handles
                DrawHandles(graphics);
                // 4. Draw description
                DrawDescription(graphics);
                // 5. Draw center
                DrawRegionCenter(graphics);
                // Restore color
                BackColor = tempBackColor;
                return;
            }
            if (IsSelected)
            {
                // 1. Draw filled region
                DrawRegion(graphics);
                // 2. Draw handles
                DrawHandles(graphics);
            }
            // 3. Draw border
            DrawBorder(graphics);
            // 4. Draw center
            DrawRegionCenter(graphics);
            // 5. Draw description
            DrawDescription(graphics);
        }
        public override void DrawHandle(Graphics graphics, float x, float y)
        {
            RectangleF handleRect = new RectangleF(x - HandleSize / 2, y - HandleSize / 2, HandleSize, HandleSize);
            using (var brush = new SolidBrush(Color.FromArgb(Alpha * 2, HandleColor)))
            {
                graphics.FillRectangle(brush, handleRect);
            }
            Pen pen = new Pen(HandleColor, BorderWidth);
            graphics.DrawRectangle(pen, Rectangle.Round(handleRect));
        }
        public override void DrawHandle(Graphics graphics, PointF point)
        {
        }
        public override ShapeHandleType GetHandleType(PointF point)
        {
            RectangleF rectangle = Region;
            // Calculate midpoint coordinates
            float midX = rectangle.Left + rectangle.Width / 2;
            float midY = rectangle.Top + rectangle.Height / 2;
            // Four corner handles
            if (IsInHandle(point, new PointF(rectangle.Left, rectangle.Top)))
                return ShapeHandleType.TopLeft;
            if (IsInHandle(point, new PointF(rectangle.Right, rectangle.Top)))
                return ShapeHandleType.TopRight;
            if (IsInHandle(point, new PointF(rectangle.Left, rectangle.Bottom)))
                return ShapeHandleType.BottomLeft;
            if (IsInHandle(point, new PointF(rectangle.Right, rectangle.Bottom)))
                return ShapeHandleType.BottomRight;
            // Four edge midpoints
            if (IsInHandle(point, new PointF(midX, rectangle.Top)))
                return ShapeHandleType.Top;
            if (IsInHandle(point, new PointF(rectangle.Right, midY)))
                return ShapeHandleType.Right;
            if (IsInHandle(point, new PointF(midX, rectangle.Bottom)))
                return ShapeHandleType.Bottom;
            if (IsInHandle(point, new PointF(rectangle.Left, midY)))
                return ShapeHandleType.Left;
            return ShapeHandleType.None;
        }
        public override Cursor GetSystemHandleType(PointF point)
        {
            switch (GetHandleType(point))
            {
                // Four corner directions
                case ShapeHandleType.TopLeft:
                case ShapeHandleType.BottomRight:
                    return Cursors.SizeNWSE;
                case ShapeHandleType.TopRight:
                case ShapeHandleType.BottomLeft:
                    return Cursors.SizeNESW;
                // Four edge midpoints
                case ShapeHandleType.Top:
                case ShapeHandleType.Bottom:
                    return Cursors.SizeNS;
                case ShapeHandleType.Left:
                case ShapeHandleType.Right:
                    return Cursors.SizeWE;
                default: return Cursors.SizeAll;
            }
        }
        public override bool IsInRegion(PointF point)
        {
            return (GetHandleType(point) != ShapeHandleType.None)
                || _rectangleF.Contains(new Point((int)point.X, (int)point.Y));
        }
        public override bool IsInBackground(PointF point)
        {
            return _rectangleF.Contains(new Point((int)point.X, (int)point.Y))
                && !(GetHandleType(point) != ShapeHandleType.None);
        }
        public override bool IsInHandle(PointF inPoint, PointF point)
        {
            // Increase detection range
            int detectionSize = HandleOutSize + 2;
            RectangleF handleRect = new RectangleF(point.X - detectionSize / 2, point.Y - detectionSize / 2,
                detectionSize, detectionSize);
            return handleRect.Contains(inPoint);
        }
        public override bool IsInRotateHandle(PointF point)
        {
            return false;
        }
        #endregion

        #region Delegate Callback Method Overrides
        public override void ExecuteMoveCallback()
        {
            MoveEvents?.Invoke(this, Region.Location);
        }
        public override void ExecuteRotateCallback()
        {
            RotateEvents?.Invoke(this, Point);
        }
        public override void ExecuteResizeCallback()
        {
            ResizeEvents?.Invoke(this, Point);
        }
        public override void ExecuteAttachCallback()
        {
            AttachEvents?.Invoke(this, Point);
        }
        public override void ExecuteDetachCallback()
        {
            DetachEvents?.Invoke(this, Point);
        }
        public override void ExecuteSelectedCallback()
        {
            SelectedEvents?.Invoke(this, Point);
        }
        #endregion
    }
}
