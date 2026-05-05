namespace ControlROI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.loadImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.uImageWindow1 = new UserControls.UImageWindow();
            this.loadImagegrayModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(186, 455);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(935, 218);
            this.richTextBox1.TabIndex = 22;
            this.richTextBox1.Text = "";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadImageToolStripMenuItem,
            this.loadImagegrayModeToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(205, 70);
            // 
            // loadImageToolStripMenuItem
            // 
            this.loadImageToolStripMenuItem.Name = "loadImageToolStripMenuItem";
            this.loadImageToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.loadImageToolStripMenuItem.Text = "Load image";
            this.loadImageToolStripMenuItem.Click += new System.EventHandler(this.LoadimageToolStripMenuItem_Click);
            // 
            // uImageWindow1
            // 
            this.uImageWindow1.BackColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.uImageWindow1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.uImageWindow1.BackgroundGridSize = 15;
            this.uImageWindow1.ContextMenuStrip = this.contextMenuStrip1;
            this.uImageWindow1.Image = null;
            this.uImageWindow1.ImagePosition = ((System.Drawing.PointF)(resources.GetObject("uImageWindow1.ImagePosition")));
            this.uImageWindow1.InfoBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.uImageWindow1.InfoFont = new System.Drawing.Font("Arial", 12F);
            this.uImageWindow1.InfoFontColor = System.Drawing.Color.White;
            this.uImageWindow1.Location = new System.Drawing.Point(186, 12);
            this.uImageWindow1.MaximumZoom = 6400F;
            this.uImageWindow1.MinimumZoom = 0.01F;
            this.uImageWindow1.Name = "uImageWindow1";
            this.uImageWindow1.PixelGridColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.uImageWindow1.ShapeOperateMode = RoiControllers.ShapeOperateMode.None;
            this.uImageWindow1.ShowpixelBorder = false;
            this.uImageWindow1.Size = new System.Drawing.Size(935, 437);
            this.uImageWindow1.TabIndex = 5;
            this.uImageWindow1.Text = "uImageWindow1";
            this.uImageWindow1.ZoomFactor = 1F;
            this.uImageWindow1.ZoomIncrement = 0.3F;
            // 
            // loadImagegrayModeToolStripMenuItem
            // 
            this.loadImagegrayModeToolStripMenuItem.Name = "loadImagegrayModeToolStripMenuItem";
            this.loadImagegrayModeToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.loadImagegrayModeToolStripMenuItem.Text = "Load image (gray mode)";
            this.loadImagegrayModeToolStripMenuItem.Click += new System.EventHandler(this.loadImagegrayModeToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1133, 685);
            this.Controls.Add(this.uImageWindow1);
            this.Controls.Add(this.richTextBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RichTextBox richTextBox1;
        private UserControls.UImageWindow uImageWindow1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem loadImageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadImagegrayModeToolStripMenuItem;
    }
}

