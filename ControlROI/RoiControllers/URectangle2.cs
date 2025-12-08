using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace RoiControllers
{
    public class URectangle2 : ShapeBase
    {
        #region Fields|Properties
        #region Fields
        private PointF rotationCenter;          // Rotation center
        private int rotateHandleSize = 15;      // Rotate handle size
        #endregion
        #region Properties
        public float X { get => Region.X; set => _rectangleF.X = value; }
        public float Y { get => Region.Y; set => _rectangleF.Y = value; }
        public PointF Point { get => new PointF(X, Y); set => _rectangleF.Location = value; }
        public float Width { get => Region.Width; set => _rectangleF.Width = value; }
        public float Height { get => Region.Height; set => _rectangleF.Height = value; }
        public float RotationAngle
        {
            get => _angle;
            set
            {
                _angle = value;
            }
        }
        #endregion
        #endregion

        #region Constructors
        public URectangle2() : base()
        {
            Type = ShapeType.Rectangle2;
            Region = new RectangleF(0,0,200,200);
            RotationAngle = 0F;
            Console.WriteLine(Width);
        }
        public URectangle2(float x, float y, float width, float height, float angle) : base()
        {
            Type = ShapeType.Rectangle2;
            Region = new RectangleF(x, y, width, height);
            RotationAngle = angle;
        }
        public URectangle2(PointF location, SizeF sizeF, float angle) : base()
        {
            Type = ShapeType.Rectangle2;
            Region = new RectangleF(location, sizeF);
            RotationAngle = angle;
        }
        #endregion

        #region Basic Drawing Methods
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
        /// <summary> Draw shape description text </summary>
        private void DrawDescription(Graphics graphics)
        {
            RectangleF rectangle = Region;
            using (SolidBrush brush = new SolidBrush(Color.LightGreen))
            {
                Font descriptionFont = new Font("Arial", 9);
                string text = $"{Description}  , Position {X},{Y} Angle: {RotationAngle:F3}";
                SizeF maxTextSize = graphics.MeasureString(text, descriptionFont);
                float x = X + Width / 2 - maxTextSize.Width / 2;
                float y = Y + Height / 2 - maxTextSize.Height;
                graphics.DrawString(text, descriptionFont, brush, x, y);
            }
        }
        /// <summary> Draw all shape handles </summary>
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
            // Four edge midpoint handles: left, right, top, bottom
            DrawHandle(graphics, midX, rectangle.Top);          // Top edge midpoint
            DrawHandle(graphics, midX, rectangle.Bottom);       // Bottom edge midpoint

        }
        /// <summary> Draw vertical direction arrows (↓↓) at the middle of left and right borders </summary>
        private void DrawVerticalDirectionArrows(Graphics graphics)
        {
            RectangleF rectangle = Region;
            // 1. Calculate middle X coordinates of left and right borders
            float leftMidX = rectangle.Left;
            float rightMidX = rectangle.Right;
            float verticalCenterY = rectangle.Top + rectangle.Height / 2;
            // 2. Arrow size (adaptive to rectangle size)
            float arrowSize = Math.Min(10, rectangle.Height / 4);
            float arrowHalfSize = arrowSize / 2;
            // 3. Draw arrows
            using (Pen arrowPen = new Pen(BackColor, BorderWidth + 1))
            {
                // 3.1 Left downward arrow (vertical direction)
                PointF leftArrowCenter = new PointF(leftMidX, verticalCenterY + arrowSize);
                PointF leftArrowRight = new PointF(leftMidX + arrowHalfSize, verticalCenterY + arrowSize / 2);
                PointF leftArrowLeft = new PointF(leftMidX - arrowHalfSize, verticalCenterY + arrowHalfSize);
                graphics.DrawLine(arrowPen, leftArrowRight, leftArrowCenter);
                graphics.DrawLine(arrowPen, leftArrowLeft, leftArrowCenter);
                // 3.2 Right downward arrow (vertical direction)
                PointF rightArrowCenter = new PointF(rightMidX, verticalCenterY + arrowSize);
                PointF rightArrowLeft = new PointF(rightMidX - arrowHalfSize, verticalCenterY + arrowHalfSize);
                PointF rightArrowRight = new PointF(rightMidX + arrowHalfSize, verticalCenterY + arrowHalfSize);
                graphics.DrawLine(arrowPen, rightArrowLeft, rightArrowCenter);
                graphics.DrawLine(arrowPen, rightArrowRight, rightArrowCenter);
            }
        }
        /// <summary> Draw rectangle border </summary>
        private void DrawBorder(Graphics graphics)
        {
            // Draw rectangle
            using (Pen pen = new Pen(BackColor, BorderWidth))
            {
                graphics.DrawRectangle(pen, Rectangle.Round(Region));
            }
        }
        /// <summary> Fill rectangle region </summary>
        private void DrawRegion(Graphics graphics)
        {
            // Fill rectangle
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(Alpha, BackColor)))
            {
                graphics.FillRectangle(brush, Region);
            }
        }
        /// <summary> Draw rotate arc handle </summary>
        private void DrawRotateHandle(Graphics graphics)
        {
            // 4. Draw arc
            using (Pen arcPen = new Pen(HandleColor, 1))
            {
                graphics.DrawArc(arcPen, this.Region.Right - 3, this.Region.Top - 10,
                    rotateHandleSize, rotateHandleSize, 245, 135);
            }
        }
        /// <summary> Enable transform drawing method </summary>
        private void UseTransformDraw(Action<Graphics> method, Graphics graphics)
        {
            RectangleF rectangle = Region;
            // 1. Save original transform state
            GraphicsState state = graphics.Save();
            // 2. Set rotation center (rectangle center)
            rotationCenter = new PointF(rectangle.X + rectangle.Width / 2f, rectangle.Y + rectangle.Height / 2f);
            // 3. Apply rotation transform
            graphics.TranslateTransform(rotationCenter.X, rotationCenter.Y);
            graphics.RotateTransform(RotationAngle);
            graphics.TranslateTransform(-rotationCenter.X, -rotationCenter.Y);
            // 4. **Execute method**
            method.Invoke(graphics);
            // 5. Restore original transform state
            graphics.Restore(state);
        }
        #endregion

        #region Rotation Drawing Related
        /// <summary> Is point inside rotated rectangle </summary>
        private bool IsInRotatedRectangle(PointF point)
        {
            RectangleF rect = this.Region;
            PointF center = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
            // Rotate point back
            PointF unrotatedPoint = RotatePoint(point, center, RotationAngle);
            return rect.Contains((int)unrotatedPoint.X, (int)unrotatedPoint.Y);
        }
        #endregion

        #region Overridden Methods: Shape Drawing Related
        public override void Rotate(PointF point)
        {
            if (!IsRotating) return;
            // 1. Calculate rotation center (rectangle center)
            PointF rotateCenter = new PointF(X + Width / 2f, Y + Height / 2f);
            // 2. Calculate current mouse position vector relative to center
            PointF currentVector = new PointF(point.X - rotateCenter.X, point.Y - rotateCenter.Y);
            // 3. Calculate last mouse position vector relative to center
            PointF lastVector = new PointF(LastLocation.X - rotateCenter.X, LastLocation.Y - rotateCenter.Y);
            // 4. Calculate cross product (z component) to determine rotation direction
            float crossProduct = lastVector.X * currentVector.Y - lastVector.Y * currentVector.X;
            // 5. Calculate dot product and vector lengths to compute angle change
            float dotProduct = lastVector.X * currentVector.X + lastVector.Y * currentVector.Y;
            float lastLength = (float)Math.Sqrt(lastVector.X * lastVector.X + lastVector.Y * lastVector.Y);
            float currentLength = (float)Math.Sqrt(currentVector.X * currentVector.X + currentVector.Y * currentVector.Y);
            // 6. Numerical checks
            // Avoid division by zero
            if (lastLength > 0 && currentLength > 0)
            {
                float cosAngle = dotProduct / (lastLength * currentLength);
                // Ensure cosAngle is in valid range [-1,1] to avoid floating point errors
                cosAngle = Math.Max(-1, Math.Min(1, cosAngle));
                float angleDelta = (float)(Math.Acos(cosAngle) * (180.0 / Math.PI));
                // Determine rotation direction by cross product sign
                // Counterclockwise rotation
                if (crossProduct > 0) RotationAngle += angleDelta;
                // Clockwise rotation
                else if (crossProduct < 0) RotationAngle -= angleDelta;
                // Limit angle to 0-360 degrees
                RotationAngle = RotationAngle % 360;
                if (RotationAngle < 0) RotationAngle += 360;
            }
            LastLocation = point;
            ExecuteRotateCallback();
        }
        public override void Move(PointF point)
        {
            X += point.X;
            Y += point.Y;
            LastLocation = point;
            ExecuteMoveCallback();
        }
        public override void Resize(PointF point)
        {
            RectangleF rect = Region;
            switch (HandleType)
            {
                // Four edge midpoint handles
                case ShapeHandleType.Top:       // Top edge midpoint: adjust height (Y direction)
                    rect.Y += point.Y;
                    rect.Height = rect.Height - point.Y;
                    break;
                case ShapeHandleType.Bottom:    // Bottom edge midpoint: adjust height (Y direction)
                    rect.Height += point.Y;
                    break;
                case ShapeHandleType.Left:     // Left edge midpoint: adjust width (X direction)
                    rect.X += point.X;
                    rect.Width -= point.X;
                    break;
                case ShapeHandleType.Right:    // Right edge midpoint: adjust width (X direction)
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
            if (rect.Width > 10 && rect.Height > 10) Region = rect;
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
                // 1.1 Draw (fill) background region
                UseTransformDraw(DrawRegion, graphics);
                // 1.2 Draw horizontal direction arrows
                UseTransformDraw(DrawVerticalDirectionArrows, graphics);
                // 1.3 Draw rotate handle (arc)
                UseTransformDraw(DrawRotateHandle, graphics);
                // 1.4 Draw shape handles
                DrawHandles(graphics);
                // 2. Draw border
                UseTransformDraw(DrawBorder, graphics);
                // 3. Draw region center
                //UseTransformDraw(DrawRegionCenter, graphics);
                //// 4. Draw shape description
                //UseTransformDraw(DrawDescription, graphics);
                // Restore color
                BackColor = tempBackColor;
                return;
            }
            // Interested, draw according to selection state
            if (IsSelected)
            {
                // 1.1 Draw (fill) background region
                UseTransformDraw(DrawRegion, graphics);
                // 1.2 Draw horizontal direction arrows
                UseTransformDraw(DrawVerticalDirectionArrows, graphics);
                // 1.3 Draw rotate handle (arc)
                UseTransformDraw(DrawRotateHandle, graphics);
                // 1.4 Draw shape handles
                DrawHandles(graphics);
            }
            // 2. Draw border
            UseTransformDraw(DrawBorder, graphics);
            // 3. Draw region center
            UseTransformDraw(DrawRegionCenter, graphics);
            // 4. Draw shape description
            //UseTransformDraw(DrawDescription, graphics);
        }
        public override void DrawHandle(Graphics graphics, float x, float y)
        {
            RectangleF rectangle = Region;
            // 1. Save original transform state
            GraphicsState state = graphics.Save();
            // 2. Set rotation center (rectangle center)
            rotationCenter = new PointF(rectangle.X + rectangle.Width / 2f, rectangle.Y + rectangle.Height / 2f);
            // 3. Apply rotation transform
            graphics.TranslateTransform(rotationCenter.X, rotationCenter.Y);
            graphics.RotateTransform(RotationAngle);
            graphics.TranslateTransform(-rotationCenter.X, -rotationCenter.Y);
            // 4. Create rectangle
            Rectangle handleRect = new Rectangle((int)x - HandleSize / 2, (int)y - HandleSize / 2, HandleSize, HandleSize);
            // 5. Draw and fill
            using (Pen pen = new Pen(HandleColor))
            {
                graphics.DrawRectangle(pen, handleRect);
            }
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(Alpha * 2, HandleColor)))
            {
                graphics.FillRectangle(brush, handleRect);
            }
            // 5. Restore original transform state
            graphics.Restore(state);
        }
        public override void DrawHandle(Graphics graphics, PointF point) { }
        public override ShapeHandleType GetHandleType(PointF point)
        {
            RectangleF rectTemp = this.Region;
            // 1. Calculate rectangle center
            PointF center = new PointF(rectTemp.X + rectTemp.Width / 2f, rectTemp.Y + rectTemp.Height / 2f);
            // 2. Rotate handle original position (not rotated)
            PointF rotateHandleCenter = new PointF(rectTemp.Right - 3 + rotateHandleSize / 2f, rectTemp.Top - 10 + rotateHandleSize / 2f);
            // 3. Actual position after rotation
            PointF rotatedHandleCenter = RotatePoint(rotateHandleCenter, center, RotationAngle);
            // 4. Check if point is inside rotated handle region
            RectangleF rect = new RectangleF(rectTemp.X, rectTemp.Y, rectTemp.Width, rectTemp.Height);
            // Calculate midpoint coordinates
            int midX = (int)(rect.Left + rect.Width / 2);
            int midY = (int)(rect.Top + rect.Height / 2);
            // Rotation
            if (IsInRotateHandle(point))
                return ShapeHandleType.Rotation;
            // Four corner handles
            if (IsInHandle(point, new Point((int)rect.Left, (int)rect.Top)))
                return ShapeHandleType.TopLeft;
            if (IsInHandle(point, new Point((int)rect.Right, (int)rect.Top)))
                return ShapeHandleType.TopRight;
            if (IsInHandle(point, new Point((int)rect.Left, (int)rect.Bottom)))
                return ShapeHandleType.BottomLeft;
            if (IsInHandle(point, new Point((int)rect.Right, (int)rect.Bottom)))
                return ShapeHandleType.BottomRight;
            // Four edge midpoint handles
            if (IsInHandle(point, new Point(midX, (int)rect.Top)))
                return ShapeHandleType.Top;
            if (IsInHandle(point, new Point((int)rect.Right, midY)))
                return ShapeHandleType.Right;
            if (IsInHandle(point, new Point(midX, (int)rect.Bottom)))
                return ShapeHandleType.Bottom;
            if (IsInHandle(point, new Point((int)rect.Left, midY)))
                return ShapeHandleType.Left;
            return ShapeHandleType.None;
        }
        public override Cursor GetSystemHandleType(PointF point)
        {
            ShapeHandleType handleType = GetHandleType(point);
            // Rotate handle returns hand cursor
            if (handleType == ShapeHandleType.Rotation) return Cursors.Hand;
            // If not on any handle, return default cursor
            if (handleType == ShapeHandleType.None) return Cursors.SizeAll;
            // Calculate rotated angle (0°~360°)
            float angle = RotationAngle % 360;
            if (angle < 0) angle += 360;
            // Adjust cursor direction according to rotation angle
            switch (handleType)
            {
                // Four corner handles
                case ShapeHandleType.TopLeft:
                case ShapeHandleType.BottomRight:
                    // Default is SizeNWSE (top left ↖ bottom right ↘) 4
                    if (angle >= 25 && angle < 70) return Cursors.SizeNS;
                    if (angle >= 70 && angle < 115) return Cursors.SizeNESW;
                    if (angle >= 115 && angle < 160) return Cursors.SizeWE;
                    if (angle >= 160 && angle < 205) return Cursors.SizeNWSE;
                    if (angle >= 205 && angle < 250) return Cursors.SizeNS;
                    if (angle >= 250 && angle < 295) return Cursors.SizeNS;
                    if (angle >= 295 && angle < 340) return Cursors.SizeWE;
                    if (angle >= 340 && angle < 25) return Cursors.SizeNESW;
                    return Cursors.SizeNWSE;

                case ShapeHandleType.TopRight:
                case ShapeHandleType.BottomLeft:
                    // Default is SizeNESW (top right ↗ bottom left ↙)
                    if (angle >= 25 && angle < 70) return Cursors.SizeWE;
                    if (angle >= 70 && angle < 115) return Cursors.SizeNWSE;
                    if (angle >= 115 && angle < 160) return Cursors.SizeNS;
                    if (angle >= 160 && angle < 205) return Cursors.SizeNESW;
                    if (angle >= 205 && angle < 250) return Cursors.SizeWE;
                    if (angle >= 250 && angle < 295) return Cursors.SizeNWSE;
                    if (angle >= 295 && angle < 340) return Cursors.SizeNS;
                    if (angle >= 340 && angle < 25) return Cursors.SizeNESW;
                    return Cursors.SizeNESW;

                // Four edge midpoint handles
                case ShapeHandleType.Top:
                case ShapeHandleType.Bottom:
                    // Default is SizeNESW (top right ↗ bottom left ↙)
                    if (angle >= 25 && angle < 70) return Cursors.SizeNESW;
                    if (angle >= 70 && angle < 115) return Cursors.SizeWE;
                    if (angle >= 115 && angle < 160) return Cursors.SizeNWSE;
                    if (angle >= 160 && angle < 205) return Cursors.SizeNS;
                    if (angle >= 205 && angle < 250) return Cursors.SizeNESW;
                    if (angle >= 250 && angle < 295) return Cursors.SizeWE;
                    if (angle >= 295 && angle < 340) return Cursors.SizeNWSE;
                    if (angle >= 340 && angle < 25) return Cursors.SizeNESW;
                    return Cursors.SizeNS;

                case ShapeHandleType.Left:
                case ShapeHandleType.Right:
                    // Default is SizeNESW (top right ↗ bottom left ↙)
                    if (angle >= 25 && angle < 70) return Cursors.SizeNWSE;
                    if (angle >= 70 && angle < 115) return Cursors.SizeNS;
                    if (angle >= 115 && angle < 160) return Cursors.SizeNESW;
                    if (angle >= 160 && angle < 205) return Cursors.SizeWE;
                    if (angle >= 205 && angle < 250) return Cursors.SizeNWSE;
                    if (angle >= 250 && angle < 295) return Cursors.SizeNS;
                    if (angle >= 295 && angle < 340) return Cursors.SizeNESW;
                    if (angle >= 340 && angle < 25) return Cursors.SizeNESW;
                    return Cursors.SizeWE;
                default:
                    return Cursors.SizeAll;
            }
        }
        public override bool IsInRegion(PointF point)
        {
            // First check handle
            if (GetHandleType(point) != ShapeHandleType.None)
                return true;
            // Check rotate region
            if (IsInRotateHandle(point))
                return true;
            // Check if inside rotated rectangle
            return IsInRotatedRectangle(point);
        }
        public override bool IsInBackground(PointF point)
        {
            return IsInRotatedRectangle(point) && GetHandleType(point) == ShapeHandleType.None;
        }
        public override bool IsInHandle(PointF inPoint, PointF point)
        {
            // 1. Create handle rectangle, calculate rotation center.
            int detectionSize = HandleOutSize + 5;
            RectangleF rectangle = new RectangleF(
                point.X - detectionSize / 2f,
                point.Y - detectionSize / 2f,
                detectionSize, detectionSize);
            // 2. Calculate rectangle center point
            PointF center = new PointF(X + Width / 2f, Y + Height / 2f);
            // 3. Rotate detection point back to unrotated rectangle coordinate system
            PointF unrotatedPoint = RotatePoint(inPoint, center, -RotationAngle);
            // 4. Check if rotated-back point is inside original rectangle
            return rectangle.Contains(unrotatedPoint);
        }
        public override bool IsInRotateHandle(PointF point)
        {
            RectangleF rect = Region;
            // 1. Calculate rectangle center
            PointF center = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
            // 2. Rotate handle original position (before rotation)
            PointF rotateHandleCenter = new PointF(rect.Right - 3 + rotateHandleSize / 2f, rect.Top - 10 + rotateHandleSize / 2f);
            // 3. Actual position after rotation
            PointF rotatedHandleCenter = RotatePoint(rotateHandleCenter, center, RotationAngle);
            // 4. Check if point is inside rotated handle region
            RectangleF rotateHandleRect = new RectangleF(
                rotatedHandleCenter.X - rotateHandleSize / 2f,
                rotatedHandleCenter.Y - rotateHandleSize / 2f,
                rotateHandleSize, rotateHandleSize);
            return rotateHandleRect.Contains(point);
        }
        #endregion

        #region Overridden Delegate Callback Methods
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
