using System;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace RoiControllers
{
    public class URCircle : ShapeBase
    {
        #region Fields|Properties
        private float innerRadius;      // Inner circle radius
        [Description("X coordinate of the smallest bounding rectangle of the circle")]
        public float X { get => _rectangleF.X; set => _rectangleF.X = value; }
        [Description("Y coordinate of the smallest bounding rectangle of the circle")]
        public float Y { get => _rectangleF.Y; set => _rectangleF.Y = value; }
        [Description("Center coordinates of the circle")]
        public PointF Center
        {
            get => new PointF(_rectangleF.X + _rectangleF.Width / 2, _rectangleF.Y + _rectangleF.Height / 2);
            set => _rectangleF.Location = value;
        }
        [Description("Outer contour radius of the circle")]
        public float Radius => Math.Abs(Math.Min(_rectangleF.Width, _rectangleF.Height) / 2);
        [Description("Inner contour radius of the circle")]
        public float InnerRadius
        {
            get => innerRadius;
            set => innerRadius = Math.Min(Math.Max(0, Radius), Math.Max(0, value));
        }
        #endregion

        #region Constructors
        public URCircle() : base()
        {
            Type = ShapeType.Circle;
            Region = new RectangleF(0, 0, 100, 100); // Default size
            InnerRadius = 0; // Default inner radius
        }
        public URCircle(PointF center, float radius) : base()
        {
            Type = ShapeType.Circle;
            Region = new RectangleF(center.X - radius, center.Y - radius, radius * 2, radius * 2);
            InnerRadius = 0; // Default inner radius
        }
        #endregion

        #region Drawing Methods
        /// <summary> Draw outer border </summary>
        private void DrawBorder(Graphics graphics)
        {
            using (Pen brush = new Pen(BackColor))
            {
                graphics.DrawEllipse(brush, Region);
            }
        }
        /// <summary> Draw (fill) region path </summary>
        private void DrawRegion(Graphics graphics)
        {
            // Calculate fill path region (outer circle minus inner circle)
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(Region);    // Outer contour
                if (InnerRadius > 0)
                {
                    RectangleF innerRect = new RectangleF(
                        Center.X - InnerRadius,
                        Center.Y - InnerRadius,
                        InnerRadius * 2,
                        InnerRadius * 2);
                    path.AddEllipse(innerRect); // Inner contour
                }
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(Alpha, BackColor)))
                {
                    graphics.FillPath(brush, path);
                }
            }
        }
        /// <summary> Draw all handles </summary>
        private void DrawHandles(Graphics graphics)
        {
            // 1. Right outer contour handle
            DrawHandle(graphics, (Center.X + Radius), Center.Y);
            // 2. Inner circle handle
            DrawHandle(graphics, (Center.X + InnerRadius), Center.Y);
        }
        /// <summary> Draw region center </summary>
        private void DrawRegionCenter(Graphics graphics)
        {
            // 1. Calculate rectangle center coordinates
            int centerX = (int)(Region.X + Region.Width / 2);
            int centerY = (int)(Region.Y + Region.Height / 2);
            // 2. Line half length (adaptive to rectangle size)
            int lineHalfLength = 3;
            // 3. Draw arrows
            using (Pen arrowPen = new Pen(BackColor, BorderWidth))
            {
                // 3.1 Horizontal line
                Point left = new Point(centerX - lineHalfLength, centerY);
                Point right = new Point(centerX + lineHalfLength, centerY);
                graphics.DrawLine(arrowPen, left, right);
                // 3.2 Vertical line
                Point top = new Point(centerX, centerY - lineHalfLength);
                Point bottom = new Point(centerX, centerY + lineHalfLength);
                graphics.DrawLine(arrowPen, top, bottom);
            }
        }
        /// <summary> Draw description text </summary>
        private void DrawDescription(Graphics graphics)
        {
            using (SolidBrush brush = new SolidBrush(Color.LightGreen))
            {
                Font descriptionFont = new Font("Arial", 9);
                string text = $"{Description}, Radius: {Radius}, Difference between outer and inner diameter: {Radius - innerRadius}";
                SizeF maxTextSize = graphics.MeasureString(text, descriptionFont);
                float x = X + Region.Width / 2 - maxTextSize.Width / 2;
                float y = Y + Region.Height / 2 - maxTextSize.Height;
                graphics.DrawString(text, descriptionFont, brush, x, y);
            }
        }
        #endregion

        #region Abstract Method Overrides
        public override void Move(PointF point)
        {
            X += point.X;
            Y += point.Y;
            LastLocation = point;
            ExecuteMoveCallback();
        }
        public override void Rotate(PointF point)
        {
        }
        public override void Resize(PointF point)
        {
            switch (HandleType)
            {
                // Right handle: adjust outer size
                case ShapeHandleType.Right:
                    RectangleF rect = new RectangleF(
                        Region.X - point.X / 2,
                        Region.Y - point.X / 2,
                        Region.Width + point.X,
                        Region.Height + point.X);
                    Region = rect;
                    InnerRadius = Radius > InnerRadius - 10 ? InnerRadius : InnerRadius - 10;
                    break;
                // Inner handle: adjust inner radius
                case ShapeHandleType.Inner:
                    float newInnerRadius = InnerRadius;
                    newInnerRadius += point.X;
                    newInnerRadius = (newInnerRadius + 10) < Radius ? newInnerRadius : Radius - 10;
                    InnerRadius = newInnerRadius;
                    break;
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
                // 1. Draw outer contour
                DrawBorder(graphics);
                // 2. Calculate fill path region (outer circle minus inner circle)
                DrawRegion(graphics);
                // 3. Draw handles
                DrawHandles(graphics);
                // 4. Draw shape description
                DrawDescription(graphics);
                // 5. Draw region center
                DrawRegionCenter(graphics);
                // Restore color
                BackColor = tempBackColor;
                return;
            }

            if (IsSelected)
            {
                // 1. Calculate fill path region (outer circle minus inner circle)
                DrawRegion(graphics);
                // 2. Draw handles
                DrawHandles(graphics);
            }
            // 3. Draw outer contour
            DrawBorder(graphics);
            // 4. Draw shape description
            DrawDescription(graphics);
            // 5. Draw region center
            DrawRegionCenter(graphics);
        }
        public override void DrawHandle(Graphics graphics, float x, float y)
        {
            // 1. Calculate handle region
            RectangleF handleRect = new RectangleF(x - HandleSize / 2, y - HandleSize / 2, HandleSize + 2, HandleSize + 2);
            // 2. Fill region
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(Alpha * 2, HandleColor)))
            {
                graphics.FillRectangle(brush, handleRect);
            }
            // 3. Draw region edge
            using (Pen pen = new Pen(HandleColor, BorderWidth))
            {
                graphics.DrawRectangle(pen, Rectangle.Round(handleRect));
            }
        }
        public override void DrawHandle(Graphics graphics, PointF point)
        {
            RectangleF handleRect = new RectangleF(
                point.X - HandleSize / 2, point.Y - HandleSize / 2,
                HandleSize, HandleSize);
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(Alpha * 2, HandleColor)))
            {
                graphics.FillRectangle(brush, handleRect);
            }
            using (Pen pen = new Pen(HandleColor, BorderWidth))
            {
                graphics.DrawRectangle(pen, Rectangle.Round(handleRect));
            }
        }
        public override ShapeHandleType GetHandleType(PointF point)
        {
            // Check right handle
            Point rightHandle = new Point((int)(Center.X + Radius), (int)Center.Y);
            if (IsInHandle(point, rightHandle))
            {
                return ShapeHandleType.Right;
            }
            // Check inner handle
            Point innerHandle = new Point((int)(Center.X + InnerRadius), (int)Center.Y);
            if (IsInHandle(point, innerHandle))
            {
                return ShapeHandleType.Inner;
            }
            return ShapeHandleType.None;
        }
        public override Cursor GetSystemHandleType(PointF point)
        {
            switch (GetHandleType(point))
            {
                case ShapeHandleType.Right:
                case ShapeHandleType.Inner:
                    return Cursors.SizeWE;
                default:
                    return Cursors.SizeAll;
            }
        }
        public override bool IsInRegion(PointF point)
        {
            // If handle is not None, must be in region
            return (GetHandleType(point) != ShapeHandleType.None) || IsInBackground(point);
        }
        public override bool IsInBackground(PointF point)
        {
            Point innerHandle = new Point((int)(Center.X + InnerRadius), (int)Center.Y);
            return Region.Contains(point) && !IsInHandle(point, innerHandle);
        }
        public override bool IsInHandle(PointF inPoint, PointF point)
        {
            int detectionSize = HandleOutSize + 2;
            RectangleF handleRect = new RectangleF(
                point.X - detectionSize / 2, point.Y - detectionSize / 2,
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
            MoveEvents?.Invoke(this, Center);
        }
        public override void ExecuteRotateCallback()
        {
            RotateEvents?.Invoke(this, Center);
        }
        public override void ExecuteResizeCallback()
        {
            ResizeEvents?.Invoke(this, Center);
        }
        public override void ExecuteAttachCallback()
        {
            AttachEvents?.Invoke(this, Center);
        }
        public override void ExecuteDetachCallback()
        {
            DetachEvents?.Invoke(this, Center);
        }
        public override void ExecuteSelectedCallback()
        {
            SelectedEvents?.Invoke(this, Center);
        }

        #endregion
    }
}
