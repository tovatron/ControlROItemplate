using System;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;

namespace RoiControllers
{
    /// <summary> Shape base class </summary>
    public abstract class ShapeBase:ShapeUpdateEvents
    {
        #region Fields, Properties
        #region Fields
        private string _name = "Shape";               // Shape name
        private string _description = "Shape description";    // Shape description
        protected RectangleF _rectangleF;            // Shape (actual rectangle) region
        protected Color _backColor = Color.Blue;     // Fill color
        protected Color _handleColor = Color.Orange; // Handle color
        protected Color _selectedColor = Color.Blue; // Color when selected
        protected Color _interestColor = Color.Red; // Interest color, used when not interested
        protected float _borderWidth = 0;            // Border line width
        protected byte _alpha = 20;                  // Transparency            
        protected int _handleSize = 8;               // Visual size of handle
        protected int _handleOutSize = 16;           // Outer region size of handle (larger than visual)
        protected bool _isSelected = true;           // Selected state
        protected bool _isInterest = true;           // Interested state
        protected bool isRotating = false;           // Is rotating
        protected PointF _lastLocation = PointF.Empty;   // Position
        protected ShapeType _type = ShapeType.None;  // Shape type
        protected ShapeHandleType _handleType;       // Shape handle type    
        protected float _angle = 0F;       // Shape handle type
        #endregion

        #region Properties
        /// <summary> Shape name </summary>
        [Category("User Properties")]
        [Description("Shape name")]
        public string Name { get => _name; set => _name = value; }
        /// <summary> Shape description </summary>
        [Category("User Properties")]
        [Description("Shape description")]
        public string Description { get => _description; set => _description = value; }
        /// <summary> Shape fill background color </summary>
        [Category("User Properties")]
        [Description("Shape fill background color")]
        public Color BackColor { get => _backColor; set => _backColor = value; }
        /// <summary> Shape handle fill color </summary>
        [Category("User Properties")]
        [Description("Shape handle fill color")]
        public Color HandleColor { get => _handleColor; set => _handleColor = value; }
        /// <summary> Fill color when shape is selected </summary>
        [Category("User Properties")]
        [Description("Fill color when shape is selected")]
        public Color SelectedColor { get => _selectedColor; set => _selectedColor = value; }
        /// <summary> Interest color, background color when interested state is False </summary>
        [Category("User Properties")]
        [Description("Interest color, background color when interested state is False")]
        public Color InterestColor {  get => _interestColor;  set => _interestColor = value;  }
        /// <summary> Border line width</summary>
        [Category("User Properties")]
        [Description("Border line width")]
        public float BorderWidth { get => _borderWidth; set => _borderWidth = value; }
        /// <summary> Angle</summary>
        [Category("User Properties")]
        [Description("Angle")]
        public float Angle { get => _angle; set => _angle = value; }

        /// <summary> Transparency</summary>
        [Category("User Properties")]
        [Description("Transparency")]
        public byte Alpha { get => _alpha; set => _alpha = value; }
        /// <summary> Handle size</summary>
        [Category("User Properties")]
        [Description("Handle size")]
        public int HandleSize
        {
            get => _handleSize;
            set
            {
                if (_handleSize != value)
                {
                    _handleSize = value;
                    HandleOutSize = value * 2;
                }
            }
        }
        /// <summary> Handle expanded size</summary>
        [Category("User Properties")]
        [Description("Handle expanded size")]
        public int HandleOutSize
        {
            get => _handleOutSize;
            set
            {
                if (_handleOutSize != value)
                {
                    _handleOutSize = value;
                    _handleSize = value / 2;
                }
            }
        }
        /// <summary> Selected state</summary>
        [Category("User Properties")]
        [Description("Selected state")]
        public bool IsSelected  { get => _isSelected; set => _isSelected = value;  }
        /// <summary> Interested state</summary>
        [Category("User Properties")]
        [Description("Interested state")]
        public bool IsInterest { get => _isInterest; set => _isInterest = value; }
        /// <summary> Last position </summary>
        [Category("User Properties")]
        [Description("Last position")]
        public PointF LastLocation { get => _lastLocation; set => _lastLocation = value; }
        /// <summary> Shape type </summary>
        [Category("User Properties")]
        [Description("Shape type")]
        public ShapeType Type { get=> _type; set => _type = value; }
        /// <summary> Rotation enabled </summary>
        [Category("User Properties")]
        [Description("Rotation enabled")]
        public bool IsRotating { get => isRotating; set => isRotating = value; }
        /// <summary> Handle type </summary>
        [Category("User Properties")]
        [Description("Handle type")]
        public ShapeHandleType HandleType { get => _handleType; set => _handleType = value; }
        /// <summary> Shape region </summary>
        [Category("User Properties")]
        [Description("Shape region")]
        public RectangleF Region { get => _rectangleF; set => _rectangleF = value; }
        /// <summary> Shape position </summary>
        [Category("User Properties")]
        [Description("Shape position")]
        public PointF Location { get => _rectangleF.Location; set => _rectangleF.Location = value;  }
        #endregion

        #region Event Methods
        /// <summary> Execute selected callback </summary>
        public abstract void ExecuteSelectedCallback();
        /// <summary> Execute move callback </summary>
        public abstract void ExecuteMoveCallback();
        /// <summary> Execute rotate callback </summary>
        public abstract void ExecuteRotateCallback();
        /// <summary> Execute resize callback </summary>
        public abstract void ExecuteResizeCallback();
        /// <summary> Execute attach callback </summary>
        public abstract void ExecuteAttachCallback();
        /// <summary> Execute detach callback </summary>
        public abstract void ExecuteDetachCallback();
        #endregion
        #endregion

        #region Constructors
        protected ShapeBase()
        {

        }
        protected ShapeBase(PointF point,int radius)
        {

        }
        protected ShapeBase(int x,int y,int width,int height)
        {

        }
        protected ShapeBase(double x, double y, double width, double height,double angle)
        {

        }
        #endregion

        #region Rotation Calculation
        /// <summary>
        /// Calculate the four corners of a rotated rectangle
        /// </summary>
        /// <param name="center">Rectangle center point</param>
        /// <param name="width">Rectangle width</param>
        /// <param name="height">Rectangle height</param>
        /// <param name="angle">Rotation angle (degrees)</param>
        /// <returns>Array of four corners after rotation</returns>
        public static PointF[] GetRotatedRectangleCorners(PointF center, float width, float height, float angle)
        {
            // Convert angle to radians
            float radians = angle * (float)Math.PI / 180f;
            float cos = (float)Math.Cos(radians);
            float sin = (float)Math.Sin(radians);
            // Calculate half width and half height
            float halfWidth = width / 2;
            float halfHeight = height / 2;
            // Four corners relative to center (not rotated)
            PointF[] corners = new PointF[4];
            corners[0] = new PointF(-halfWidth, -halfHeight); // Top left
            corners[1] = new PointF(halfWidth, -halfHeight);  // Top right
            corners[2] = new PointF(halfWidth, halfHeight);    // Bottom right
            corners[3] = new PointF(-halfWidth, halfHeight);  // Bottom left
            // Rotate each corner and add center coordinates
            for (int i = 0; i < 4; i++)
            {
                // Apply rotation matrix
                float x = corners[i].X * cos - corners[i].Y * sin;
                float y = corners[i].X * sin + corners[i].Y * cos;
                // Translate back to center
                corners[i] = new PointF(x + center.X, y + center.Y);
            }
            return corners;
        }

        /// <summary> Calculate rotated rectangle vertices </summary>
        public PointF[] GetRotatedRectangleCorners(RectangleF rect, float angleDegrees)
        {
            PointF center = new PointF(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
            float angleRadians = angleDegrees * (float)Math.PI / 180f;
            PointF[] corners = new PointF[4];
            corners[0] = RotatePoint(new PointF(rect.X, rect.Y), center, angleRadians);
            corners[1] = RotatePoint(new PointF(rect.X + rect.Width, rect.Y), center, angleRadians);
            corners[2] = RotatePoint(new PointF(rect.X + rect.Width, rect.Y + rect.Height), center, angleRadians);
            corners[3] = RotatePoint(new PointF(rect.X, rect.Y + rect.Height), center, angleRadians);
            return corners;
        }
        /// <summary>Rotate point</summary>
        /// <param name="pointToRotate">Point to rotate </param>
        /// <param name="centerPoint">Rotation center point</param>
        /// <param name="angleInDegrees">Rotation angle (degrees) </param>
        /// <return>Returns new coordinates of rotated point.</return>
        public PointF RotatePoint(PointF point, PointF center, float angleInDegrees)
        {
            float angleInRadians = angleInDegrees * (float)Math.PI / 180f;
            float cosTheta = (float)Math.Cos(angleInRadians);
            float sinTheta = (float)Math.Sin(angleInRadians);
            float dx = point.X - center.X;
            float dy = point.Y - center.Y;
            return new PointF(dx * cosTheta - dy * sinTheta + center.X, dx * sinTheta + dy * cosTheta + center.Y);
        }
        #endregion

        #region Other Methods
        /// <summary> Get shape type, output shape data </summary>
        public void GetTypeShape(ShapeType type, out double[] data)
        {
            switch (type)
            {
                case ShapeType.Rectangle:
                    data = new double[4];
                    URectangle rectangle = this as URectangle;
                    data[0] = rectangle.X;
                    data[1] = rectangle.Y;
                    data[2] = rectangle.Width;
                    data[3] = rectangle.Height;
                    return;
                case ShapeType.Rectangle2:
                    data = new double[5];
                    URectangle2 rectangle2 = this as URectangle2;
                    data[0] = rectangle2.X;
                    data[1] = rectangle2.Y;
                    data[2] = rectangle2.Width;
                    data[3] = rectangle2.Height;
                    data[4] = rectangle2.RotationAngle;
                    return;
                case ShapeType.Circle:
                    data = new double[3];
                    URCircle circle = this as URCircle;
                    data[0] = circle.Center.X;
                    data[1] = circle.Center.Y;
                    data[2] = circle.Radius;
                    return;
                case ShapeType.Ellipse:
                    data = new double[5];
                    return;
                case ShapeType.Polygon:
                    data = new double[5];
                    return;
                case ShapeType.None:
                    data = new double[5];
                    return;
                default:
                    throw new ArgumentException("Unknown shape type");
            }
        }
        /// <summary> Get shape type, return corresponding shape object instance </summary>
        public T GetTypeShape<T>(ShapeType type) where T : ShapeBase
        {
            try
            {
                return this as T;
            }
            catch (Exception)
            {
                throw new ArgumentException("Unknown shape type");
            }
        }
        /// <summary> Create shape object: according to input shape type and position </summary>
        public static ShapeBase CreateShapeObject(ShapeType type,PointF point)
        {
            switch (type)
            {
                case ShapeType.Rectangle:
                    return new URectangle(point.X, point.Y, 50, 50);
                case ShapeType.Rectangle2:
                    return new URectangle2(point.X, point.Y, 50, 50, 0);
                case ShapeType.Circle:
                    return new URCircle(point, 50);
                default:
                    return new URectangle((int)point.X, (int)point.Y, 50, 50);
            }
        }
        /// <summary> Draw shape with handle: draw input rectangle, restore original position after drawing</summary>
        public void DrawShapeWithHandle(Graphics graphics, RectangleF rect)
        {
            RectangleF tempRect = Region;
            Region = rect;
            DrawShapeWithHandle(graphics);
            Region = tempRect;
        }
        /// <summary> Move and save last position, 1 is converted point, 2 is actual point</summary>
        public void Move(PointF pointF1,PointF pointF2)
        {
            Move(pointF1);
            LastLocation = pointF2;
        }
        /// <summary> Resize and save last position, 1 is converted point, 2 is actual point</summary>
        public void Resize(PointF pointF1, PointF pointF2)
        {
            Resize(pointF1);
            LastLocation = pointF2;
        }
        #endregion

        #region Abstract Methods: Drawing shape related methods.
        /// <summary> Adjust shape angle </summary>
        public abstract void Rotate(PointF point);
        /// <summary> Adjust shape position </summary>
        public abstract void Move(PointF point);
        /// <summary> Adjust shape size </summary>
        public abstract void Resize(PointF point);
        /// <summary> Draw shape with handle: draw handle when selected, draw outline when not selected </summary>
        public abstract void DrawShapeWithHandle(Graphics graphics);
        /// <summary>Draw shape handle </summary>
        public abstract void DrawHandle(Graphics graphics, float x, float y);
        /// <summary>Draw shape handle </summary>
        public abstract void DrawHandle(Graphics graphics, PointF point);
        /// <summary> Get custom handle type to display: according to input point</summary>
        public abstract ShapeHandleType GetHandleType(PointF point);
        /// <summary> Get system handle type: according to input point </summary>
        public abstract Cursor GetSystemHandleType(PointF point);
        /// <summary> Is input point inside rectangle region </summary>
        public abstract bool IsInRegion(PointF point);
        /// <summary> Is input point inside rectangle background region (only background, not including handle intersection) </summary>
        public abstract bool IsInBackground(PointF point);
        /// <summary> Is input point inside handle range (input point, center point) </summary>
        public abstract bool IsInHandle(PointF inPoint, PointF point);
        /// <summary> Is input point inside rotate handle range </summary>
        public abstract bool IsInRotateHandle(PointF point);
        #endregion
    }

    #region Enum Types
    /// <summary> Handle type </summary>
    public enum ShapeHandleType
    {
        None,
        [Description("Rotate")]
        Rotation,
        [Description("Center")]
        Center,
        [Description("Inner")]
        Inner,
        [Description("Left")]
        Left,
        [Description("Top")]
        Top,
        [Description("Right")]
        Right,
        [Description("Bottom")]
        Bottom,
        [Description("Top left")]
        TopLeft,
        [Description("Top right")]
        TopRight,
        [Description("Bottom left")]
        BottomLeft,
        [Description("Bottom right")]
        BottomRight
    }
    /// <summary> Shape type </summary>
    public enum ShapeType
    {
        [Description("Rectangle")]
        Rectangle,
        [Description("Oriented rectangle")]
        Rectangle2,
        [Description("Circle")]
        Circle,
        [Description("Ellipse")]
        Ellipse,
        [Description("Polygon")]
        Polygon,
        [Description("None")]
        None
    }
    /// <summary> Shape operation mode </summary>
    public enum ShapeOperateMode
    {
        /// <summary> None</summary>
        None,
        /// <summary>Drawing</summary>
        [Description("Drawing")]
        Drawing,
        /// <summary>Selected</summary>
        [Description("Selected")]
        Selected,
        /// <summary>Move</summary>
        [Description("Move")]
        Move,
        /// <summary>Scaled</summary>
        [Description("Scaled")]
        Scaled,
        /// <summary>Rotate</summary>
        [Description("Rotate")]
        Rotote,
        /// <summary>Resize</summary>
        [Description("Resize")]
        Resize,
    }
    #endregion
}
