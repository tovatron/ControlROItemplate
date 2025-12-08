using System;
using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace UserControls
{
    public partial class UImage : Control
    {
        #region Events|Fields|Properties
        #region Events
        public event Action<PointF> MouseImagePositionChanged;      // Mouse image position changed event
        public event Action<PointF> ImagePositionChanged;
        #endregion

        #region Fields
        // ==================== Image display parameters ====================
        private Image _image;                       // Currently displayed image
        private bool _isDragImage = false;          // Whether dragging to move image
        private bool _isScaledImage = false;        // Whether dragging to scale image
        private bool _isOperateImage = false;       // Whether operating on image
        private PointF _lastDragPosition;           // Last mouse position during drag
        private PointF _imagePosition;              // Image display position in control
        protected float _zoomFactor = 1.0f;         // Current zoom factor
        private float _minimumZoom = 0.01f;         // Minimum zoom factor
        private float _maximumZoom = 20.0f;         // Maximum zoom factor
        private float _zoomIncrement = 0.3f;        // Zoom step

        // ==================== Background grid parameters ====================
        private int _backgroundGridSize = 15;                           // Background grid size (pixels)
        private Color _backColor1 = Color.FromArgb(60, 60, 60);         // Background color 1
        private Color _backColor2 = Color.FromArgb(80, 80, 80);         // Background color 2
        private PointF _imagePixelPoint = new PointF(-1.0F, -1.0F);    // Current mouse-pointed image pixel coordinates (used to get RGB value)

        // ==================== Info display parameters ====================
        private Font _infoFont = new Font("Arial", 12);                     // Info display font
        private Color _infoFontColor = Color.White;                         // Info text color
        private Color _infoBackColor = Color.FromArgb(200, 20, 20, 20);     // Info background color (semi-transparent black)

        // ==================== Info display brush parameters ====================
        private SolidBrush _infoFontBrush;       // Info font brush cache
        private SolidBrush _infoBackgroundBrush; // Info background brush cache
        private SolidBrush _gridBrush1;          // Grid color 1 brush cache
        private SolidBrush _gridBrush2;          // Grid color 2 brush cache

        // ==================== Pixel grid parameters ====================
        private bool _isShowPixelGrid = true;                            // Whether to show pixel grid
        private bool _isShowPixelBorder = true;                          // Whether to show pixel border
        private float _pixelGridThreshold = 5.0f;                        // Zoom threshold for showing pixel grid
        private Color _pixelGridColor = Color.FromArgb(20, Color.White); // Pixel grid color
        private Pen _pixelGridPen;                                       // Pixel grid pen cache

        // ==================== RGB fill parameters ==================== 
        private int[] innerRectParam = new int[4];  // Fill rectangle parameters 
        private Pen innerRectPen;                   // Inner rectangle border color
        private float pixelFillFontSize = 4;        // Pixel fill font size
        #endregion

        #region Properties
        // ==================== Property definitions ====================
        [Category("UserDefine")]
        [Description("Image displayed by the control")]
        public float ZoomFactor
        {
            get => _zoomFactor;
            set
            {
                if (_zoomFactor == value) return;
                _zoomFactor = value;
                if (value==1.0f)
                {
                    IsScaledImage = false;
                }
                else
                {
                    IsScaledImage = true;
                }
            }
        }
        /// <summary>Get or set the image displayed by the control</summary>
        [Category("UserDefine")]
        [Description("Image displayed by the control")]
        public Image Image
        {
            get => _image;
            set
            {
                if (_image == value) return;
                
                _image = value;
                CenterImage();
                Invalidate();
            }
        }
        /// <summary>Get or set the image position in the control</summary>
        [Category("UserDefine")]
        [Description("Image position")]
        public PointF ImagePosition
        {
            get => _imagePosition;
            set
            {
                if (_imagePosition == value) return;
                _imagePosition = value;
                Invalidate();
            }
        }
        /// <summary>Get the image pixel coordinates currently pointed by the mouse</summary>
        [Category("UserDefine")]
        [Description("Image pixel point corresponding to current mouse")]
        [DefaultValue(typeof(double), "-1.0, -1.0")]
        public PointF ImagePixelPoint
        {
            get => _imagePixelPoint;
            private set
            {
                if (_imagePixelPoint == value) return;
                _imagePixelPoint = value;
                Invalidate();
            }
        }

        /// <summary>Get or set background grid size (pixels)</summary>
        [Category("UserDefine")]
        [Description("Control grid size")]
        [DefaultValue("15")]
        public int BackgroundGridSize
        {
            get => _backgroundGridSize;
            set
            {
                if (_backgroundGridSize == value) return;
                _backgroundGridSize = value;
                Invalidate();  // Grid size change requires redraw
            }
        }

        /// <summary>Get or set background color 1</summary>
        [Category("UserDefine")]
        [Description("Control background color 1")]
        [DefaultValue("60, 60, 60")]
        public Color BackColor1
        {
            get => _backColor1;
            set
            {
                if (_backColor1 == value) return;

                _backColor1 = value;
                _gridBrush1 = new SolidBrush(value); 
                Invalidate();
            }
        }

        /// <summary>Get or set background color 2</summary>
        [Category("UserDefine")]
        [Description("Control background color 2")]
        [DefaultValue("80, 80, 80")]
        public Color BackColor2
        {
            get => _backColor2;
            set
            {
                if (_backColor2 == value) return;

                _backColor2 = value;
                _gridBrush2 = new SolidBrush(value);
                Invalidate();
            }
        }

        /// <summary>Get or set info display font</summary>
        [Category("UserDefine")]
        [Description("Info display font")]
        public Font InfoFont
        {
            get => _infoFont;
            set
            {
                if (_infoFont == value) return;
                _infoFont = value; 
                Invalidate();
            }
        }

        /// <summary>Get or set info text color</summary>
        [Category("UserDefine")]
        [Description("Info display color")]
        [DefaultValue(typeof(Color), "DarkGray")]
        public Color InfoFontColor
        {
            get => _infoFontColor;
            set
            {
                if (_infoFontColor == value) return;

                _infoFontColor = value;
                _infoFontBrush = new SolidBrush(value);
                Invalidate();
            }
        }

        /// <summary>Get or set info background color</summary>
        [Category("UserDefine")]
        [Description("Info background color")]
        [DefaultValue(typeof(Color), "128, 0, 0, 0")]
        public Color InfoBackColor
        {
            get => _infoBackColor;
            set
            {
                if (_infoBackColor == value) return;
                _infoBackColor = value;
                _infoBackgroundBrush = new SolidBrush(value);
                Invalidate();
            }
        }

        /// <summary>Get or set whether to show pixel grid</summary>
        [Category("UserDefine")]
        [Description("Whether to show pixel grid")]
        [DefaultValue(true)]
        public bool IsShowPixelGrid
        {
            get => _isShowPixelGrid;
            set
            {
                if (_isShowPixelGrid == value) return;
                _isShowPixelGrid = value;
                Invalidate();
            }
        }
        /// <summary>
        /// Gets or sets a value indicating whether the pixel border is displayed.
        /// </summary>
        [Category("UserDefine")]
        [Description("Turn on/off pixel border")]
        [DefaultValue(true)]
        public bool ShowpixelBorder
        {
            get => _isShowPixelBorder;
            set
            {
                if (_isShowPixelBorder == value) return;
                _isShowPixelBorder = value;
                Invalidate();
            }
        }
        /// <summary>Get or set zoom threshold for showing pixel grid</summary>
        [Category("UserDefine")]
        [Description("Zoom threshold for showing pixel grid")]
        [DefaultValue(5.0f)]
        public float PixelGridThreshold
        {
            get => _pixelGridThreshold;
            set
            {
                if (_pixelGridThreshold == value) return;
                _pixelGridThreshold = value;
                Invalidate();
            }
        }

        /// <summary>Get or set pixel grid color</summary>
        [Category("UserDefine")]
        [Description("Pixel grid color")]
        [DefaultValue(typeof(Color), "100, 255, 255, 255")]
        public Color PixelGridColor
        {
            get => _pixelGridColor;
            set
            {
                if (_pixelGridColor == value) return;
                _pixelGridColor = value;
                _pixelGridPen = new Pen(value);
                Invalidate();
            }
        }
        /// <summary>Minimum zoom factor</summary>
        [Category("UserDefine")]
        [Description("Minimum zoom factor")]
        public float MinimumZoom { 

            get => _minimumZoom;
            set
            {
                if (_minimumZoom == value) return;
                if (_minimumZoom> value)
                {
                    throw new InvalidOperationException("Value error..");
                   
                }
                _minimumZoom = value;
            }
        }
        /// <summary>Maximum zoom factor</summary>
        [Category("UserDefine")]
        [Description("Maximum zoom factor")]
        public float MaximumZoom { 
            get => _maximumZoom; 
            set
            {
                if (_maximumZoom == value) return;
                if (value < _minimumZoom)
                {
                    throw new InvalidOperationException("Value error..");
                }
                _maximumZoom = value;
            }
        }
        /// <summary>Zoom increment</summary>
        [Category("UserDefine")]
        [Description("Zoom increment")]
        public float ZoomIncrement { get => _zoomIncrement; set => _zoomIncrement = value; }
        /// <summary> Whether operating on image </summary>
        protected bool IsOperateImage { get => _isOperateImage; set => _isOperateImage = value; }
        /// <summary> Whether dragging image </summary>
        protected bool IsDragImage { get => _isDragImage; set => _isDragImage = value; }
        /// <summary> Whether scaling image </summary>
        protected bool IsScaledImage { get => _isScaledImage; set => _isScaledImage = value; }
        /// <summary> Last drag point </summary>
        protected PointF LastDragPosition { get => _lastDragPosition; set => _lastDragPosition = value; }
        #endregion

        #endregion

        #region Constructor
        public UImage()
        {
            // Enable double buffering to reduce flicker
            this.Size = new Size(200, 200);
            DoubleBuffered = true;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint |
                        ControlStyles.ResizeRedraw |
                        ControlStyles.AllPaintingInWmPaint |
                        ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();
            // Initialize brush cache
            _gridBrush1 = new SolidBrush(BackColor1);
            _gridBrush2 = new SolidBrush(BackColor2);
            _infoFontBrush = new SolidBrush(InfoFontColor);
            _infoBackgroundBrush = new SolidBrush(InfoBackColor);
            _pixelGridPen = new Pen(_pixelGridColor);
            innerRectPen = new Pen(Color.FromArgb(100, Color.White));
        }
        #endregion

        #region Image Processing Methods
        /// <summary>Convert screen coordinates to image coordinates</summary>
        protected PointF ScreenToImageCoordinates(Point screenPoint)
        {
            return new PointF((screenPoint.X - ImagePosition.X) / ZoomFactor, (screenPoint.Y - ImagePosition.Y) / ZoomFactor);
        }
        /// <summary>Get the display rectangle of the image in the control</summary>
        protected RectangleF GetImageDisplayRectangle()
        {
            if (_image == null) return RectangleF.Empty;
            return new RectangleF(ImagePosition.X, ImagePosition.Y, _image.Width * ZoomFactor, _image.Height * ZoomFactor);
        }
        /// <summary>Center the image and automatically calculate appropriate zoom factor</summary>
        protected void CenterImage()
        {
            if (_image == null) return;
            // Check if image is larger than control display area
            bool isImageLarger = _image.Width > Width || _image.Height > Height;
            // Calculate zoom factor: fit to control if image is larger, otherwise use original size
            ZoomFactor = isImageLarger ? Math.Min((float)Width / _image.Width, (float)Height / _image.Height) : 1.0f;
            // Limit zoom factor to valid range
            ZoomFactor = Math.Max(MinimumZoom, Math.Min(MaximumZoom, ZoomFactor));
            // Calculate display size after zoom
            float displayWidth = _image.Width * ZoomFactor;
            float displayHeight = _image.Height * ZoomFactor;
            // Calculate center position
            ImagePosition = new PointF((Width - displayWidth) / 2, (Height - displayHeight) / 2);
            Invalidate();
        }
        /// <summary>Reset image display (restore zoom factor to 1.0 and center)</summary>
        public void ResetImage()
        {
            ZoomFactor = 1.0f;  // Reset zoom factor
            CenterImage();       // Center display
        }
        /// <summary>Get pixel color at specified image coordinates</summary>
        protected Color GetPixelColorAt(PointF imagePoint)
        {
            // Check if coordinates are valid
            if (_image == null || imagePoint.X < 0 || imagePoint.X >= _image.Width
                || imagePoint.Y < 0 || imagePoint.Y >= _image.Height)
            {
                return Color.Empty;  // Invalid coordinates return empty color
            }
            try
            {
                // If Bitmap, get pixel directly
                if (_image is Bitmap bitmap)
                    return bitmap.GetPixel((int)imagePoint.X, (int)imagePoint.Y);
                // Other Image types, create temporary Bitmap to get pixel
                using (Bitmap tempBitmap = new Bitmap(_image))
                    return tempBitmap.GetPixel((int)imagePoint.X, (int)imagePoint.Y);
            }
            catch { return Color.Empty;  }
        }
        /// <summary>Draw background grid</summary>
        protected void DrawBackgroundGrid(PaintEventArgs e)
        {
            // Get region to redraw
            Rectangle clipRect = e.ClipRectangle;
            // Calculate grid start position (align to grid boundary)
            int startX = (int)(clipRect.Left / _backgroundGridSize) * _backgroundGridSize;
            int startY = (int)(clipRect.Top / _backgroundGridSize) * _backgroundGridSize;
            // Iterate all grid cells to draw
            for (int y = startY; y < clipRect.Bottom; y += _backgroundGridSize)
            {
                for (int x = startX; x < clipRect.Right; x += _backgroundGridSize)
                {
                    // Alternate between two colors to draw grid
                    bool isAlternateCell = ((x / _backgroundGridSize) + (y / _backgroundGridSize)) % 2 == 0;
                    var brush = isAlternateCell ? _gridBrush1 : _gridBrush2;
                    e.Graphics.FillRectangle(brush, x, y, _backgroundGridSize, _backgroundGridSize);
                }
            }
        }
        /// <summary>Draw pixel grid</summary>
        protected void DrawPixelGrid(PaintEventArgs e)
        {
            if (_image == null || !IsShowPixelGrid || ZoomFactor < _pixelGridThreshold || !_isShowPixelBorder) return;

            RectangleF imageRect = GetImageDisplayRectangle();
            Rectangle clipRect = e.ClipRectangle;
            // Calculate visible image area
            int startX = Math.Max(0, (int)((clipRect.Left - imageRect.X) / ZoomFactor));
            int startY = Math.Max(0, (int)((clipRect.Top - imageRect.Y) / ZoomFactor));
            int endX = Math.Min(_image.Width, (int)((clipRect.Right - imageRect.X) / ZoomFactor) + 1);
            int endY = Math.Min(_image.Height, (int)((clipRect.Bottom - imageRect.Y) / ZoomFactor) + 1);
            // If at maximum zoom level, draw RGB fill and text
            if (ZoomFactor >= MaximumZoom - 5 - 0.1f || ZoomFactor > 50)
            {
                DrawPixelGridAndColorValues(e, startX, startY, endX, endY, imageRect);
                return;
            }
            // Optimized pixel grid drawing logic
            using (var gridPen = new Pen(_pixelGridColor))
            {
                // Draw only visible vertical lines
                for (int x = startX; x <= endX; x++)
                {
                    float screenX = (float)Math.Round(imageRect.X + x * ZoomFactor) + 0.5f;
                    e.Graphics.DrawLine(gridPen, screenX, clipRect.Top, screenX, clipRect.Bottom);
                }
                // Draw only visible horizontal lines
                for (int y = startY; y <= endY; y++)
                {
                    float screenY = (float)Math.Round(imageRect.Y + y * ZoomFactor) + 0.5f;
                    e.Graphics.DrawLine(gridPen, clipRect.Left, screenY, clipRect.Right, screenY);
                }
            }
        }
        /// <summary>Draw pixel grid with RGB fill and pixel values (with margin)</summary>
        protected void DrawPixelGridAndColorValues(PaintEventArgs e, int startX, int startY, int endX, int endY, RectangleF imageRect)
        {
            if (!(_image is Bitmap bitmap))
            {
                // If not Bitmap, create temporary Bitmap
                bitmap = new Bitmap(_image);
            }
            // Set text font (auto adjust size based on zoom level)
            float fontSize = Math.Max(4, ZoomFactor / 20);
            Font valueFont = new Font("Arial", fontSize, FontStyle.Bold);
            // Set margin ratio (10% of pixel cell)
            float marginRatio = 0.1f;
            // Calculate outer margin
            float margin = ZoomFactor * marginRatio;
            StringFormat format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            // Iterate each pixel
            for (int y = startY; y < endY; y++)
            {
                for (int x = startX; x < endX; x++)
                {
                    try
                    {
                        // 1. Pixel outer box: calculate pixel box parameters without margin
                        Color pixelColor = bitmap.GetPixel(x, y);           // Get pixel value at current pixel
                        float pixelLeft = imageRect.X + x * ZoomFactor;    // Pixel box X
                        float pixelTop = imageRect.Y + y * ZoomFactor;     // Pixel box Y
                        float pixelWidth = ZoomFactor;                     // Pixel box width
                        float pixelHeight = ZoomFactor;                    // Pixel box height

                        // 2. Pixel inner box: calculate inner rectangle with margin: start point (X+margin, Y+margin),
                        // size (width-2*margin, height-2*margin);
                        RectangleF innerRect = new RectangleF(
                            pixelLeft + margin, pixelTop + margin,
                            pixelWidth - 2 * margin, pixelHeight - 2 * margin);
                        // 3. Divide inner rectangle into three vertical parts: red, green, blue
                        float partHeight = innerRect.Height / 3;
                        // 4. Create fill rectangle areas
                        RectangleF redRect = new RectangleF(innerRect.X, innerRect.Y + partHeight / 2, innerRect.Width, partHeight);
                        RectangleF greenRect = new RectangleF(innerRect.X, innerRect.Y + 2 * partHeight / 2, innerRect.Width, partHeight);
                        RectangleF blueRect = new RectangleF(innerRect.X, innerRect.Y + 3 * partHeight / 2, innerRect.Width, partHeight);
                        // 5. Draw fill color
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(pixelColor.R, pixelColor.G, pixelColor.B)), redRect);
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(pixelColor.R, pixelColor.G, pixelColor.B)), greenRect);
                        e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(pixelColor.R, pixelColor.G, pixelColor.B)), blueRect);
                        // 6.1 Font color
                        Brush fontColor = Brushes.White;
                        if (pixelColor.R > 128 && pixelColor.G > 128 && pixelColor.B > 128)
                            fontColor = Brushes.Black;
                        // 6.2 Draw text: partial text
                        e.Graphics.DrawString($"R:{pixelColor.R.ToString("D3")}", valueFont, fontColor, redRect, format);
                        e.Graphics.DrawString($"G:{pixelColor.G.ToString("D3")}", valueFont, fontColor, greenRect, format);
                        e.Graphics.DrawString($"B:{pixelColor.B.ToString("D3")}", valueFont, fontColor, blueRect, format);
                        // 6.3 Draw pixel boundary (outer border)
                        e.Graphics.DrawRectangle(Pens.Black, pixelLeft, pixelTop, pixelWidth, pixelHeight);
                        innerRectParam[0] = (int)(innerRect.X + innerRect.Width / 4);
                        innerRectParam[1] = (int)(innerRect.Y + (innerRect.Height / 5.5));
                        innerRectParam[2] = (int)innerRect.Width / 2;
                        innerRectParam[3] = (int)(innerRect.Height / 1.5);
                        // Draw inner border
                        if (pixelColor.R > 128 && pixelColor.G > 128 && pixelColor.B > 128)
                            e.Graphics.DrawRectangle(new Pen(Color.FromArgb(100, Color.Black)), innerRectParam[0], innerRectParam[1], innerRectParam[2], innerRectParam[3]);
                        else
                            e.Graphics.DrawRectangle(innerRectPen, innerRectParam[0], innerRectParam[1], innerRectParam[2], innerRectParam[3]);
                    }
                    catch
                    {
                    }
                }
            }
            // Release created temporary Bitmap
            if (bitmap != _image)
            {
                bitmap.Dispose();
            }
            valueFont.Dispose();
            format.Dispose();
        }
        /// <summary>Draw image info text</summary>
        protected void DrawImageInfoText(PaintEventArgs e)
        {
            // ===== Prepare display info =====
            // 1. Image dimension info
            string imageDimensions = $"W*H {_image.Width:D4}*{_image.Height:D4}  ";
            // 2. Coordinate info
            string xCoord = ImagePixelPoint.X >= 0 ? ImagePixelPoint.X.ToString("0000.0") : "N/A";
            string yCoord = ImagePixelPoint.Y >= 0 ? ImagePixelPoint.Y.ToString("0000.0") : "N/A";
            string coordinateInfo = $"X,{xCoord} Y,{yCoord}";
            // 3. Color info
            Color pixelColor = GetPixelColorAt(ImagePixelPoint);
            string rValue = pixelColor != Color.Empty ? pixelColor.R.ToString("D3") : "N/A";
            string gValue = pixelColor != Color.Empty ? pixelColor.G.ToString("D3") : "N/A";
            string bValue = pixelColor != Color.Empty ? pixelColor.B.ToString("D3") : "N/A";
            string colorInfo = $"R:{rValue} G:{gValue} B:{bValue}";
            // 4. Zoom factor 
            string imageScale = $" {ZoomFactor.ToString("0000.000")} ";
            // Combine display text
            string displayText = $"{imageDimensions}|{coordinateInfo}|{colorInfo} |{imageScale}";
            string textSize = $"W*H 9999 * 9999 | X,9999.9 Y,9999.9 | R:255 G:255 B:255 | 9999.999";
            // Calculate info display area size
            SizeF maxTextSize = e.Graphics.MeasureString(textSize, InfoFont);
            // Calculate text position (bottom right corner, leave margin)
            float textX = ClientSize.Width - maxTextSize.Width;
            float textY = ClientSize.Height - maxTextSize.Height;
            // Ensure text does not exceed control boundary
            textX = Math.Max(10, textX);
            textY = Math.Max(10, textY);
            // Draw text background (semi-transparent rectangle)
            e.Graphics.FillRectangle(_infoBackgroundBrush,0, textY, ClientSize.Width, 30);
            // Draw text
            e.Graphics.DrawString(displayText, InfoFont, _infoFontBrush, textX, textY);
        }
        #endregion

        #region Override Event Methods
        /// <summary>Draw control</summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            // Set image drawing parameters - use nearest neighbor interpolation to keep sharpness
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            // 1. Draw background grid
            if (IsShowPixelGrid) DrawBackgroundGrid(e);
            if (_image == null) return;
            // 2. Draw image
            RectangleF imageRect = GetImageDisplayRectangle();
            e.Graphics.DrawImage(_image, imageRect);
            // 3. Draw pixel grid - temporarily disable anti-aliasing
            SmoothingMode oldMode = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.None;
            DrawPixelGrid(e);
            // Restore drawing parameters 
            e.Graphics.SmoothingMode = oldMode;
            // 4. Draw image info
            DrawImageInfoText(e);
        }
        /// <summary>Called when control size changes</summary>
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CenterImage();
        }
        /// <summary>Called when control is double-clicked</summary>
        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            ResetImage();  // Double-click to reset image display
        }
        /// <summary>Called when mouse button is pressed</summary>
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if(_image==null) return;
            RectangleF imageRect = GetImageDisplayRectangle();
            if (e.Button == MouseButtons.Left && imageRect.Contains(e.Location))
            {
                IsOperateImage = true;
                IsDragImage = true;
                LastDragPosition = e.Location;  // Record drag start position
                Cursor = Cursors.Hand;           // Change mouse cursor shape
            }
        }
        /// <summary>Called when mouse button is released</summary>
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            IsDragImage = false;
            IsScaledImage = false;
            IsOperateImage = false;
            Cursor = Cursors.Default;
        }
        /// <summary>Called when mouse moves</summary>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_image == null) return;
            // Update image coordinates currently pointed by mouse
            RectangleF imageRect = GetImageDisplayRectangle();
            ImagePixelPoint = imageRect.Contains(e.Location) ? ScreenToImageCoordinates(e.Location) : new PointF(-1, -1);
            MouseImagePositionChanged?.Invoke(ImagePixelPoint);
            if (IsOperateImage && IsDragImage)
            {
                // Handle mouse drag to pan image
                if (e.Button == MouseButtons.Left)
                {
                    _imagePosition.X += (e.X - LastDragPosition.X);
                    _imagePosition.Y += (e.Y - LastDragPosition.Y);
                    LastDragPosition = e.Location;
                    Invalidate();  // Request重绘
                }
            }
        }
        /// <summary>Called when mouse wheel is scrolled</summary>
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_image == null) return;
            // 1. Get mouse position before zoom (image coordinates)
            PointF mouseImagePosition = ScreenToImageCoordinates(e.Location);
            // 2. Adjust zoom factor according to wheel direction, limit zoom factor to valid range
            ZoomFactor += (e.Delta > 0 ? (ZoomIncrement * ZoomFactor / 2) : (-ZoomIncrement * ZoomFactor / 2));
            ZoomFactor = Math.Max(MinimumZoom, Math.Min(MaximumZoom, ZoomFactor));
            // 3. Calculate mouse position after zoom (screen coordinates)
            PointF mouseScreenPositionAfterZoom = new PointF(
                mouseImagePosition.X * ZoomFactor + ImagePosition.X,
                mouseImagePosition.Y * ZoomFactor + ImagePosition.Y);
            // 4. Adjust image position to keep mouse-pointed image point stationary
            _imagePosition.X += (e.Location.X - mouseScreenPositionAfterZoom.X);
            _imagePosition.Y += (e.Location.Y - mouseScreenPositionAfterZoom.Y);
            IsScaledImage = true;
            Invalidate();  // Request重绘
        }
        #endregion
    }
}
