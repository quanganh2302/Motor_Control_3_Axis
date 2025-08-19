
namespace _3Axes_Motor_Control
{
    partial class MapPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MapPage));
            this.XYMap = new _3Axes_Motor_Control.DSM_CustomUI.DSM_GridMap();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // XYMap
            // 
            this.XYMap.BackGroundColor = System.Drawing.Color.Empty;
            this.XYMap.BorderColor = System.Drawing.Color.SlateBlue;
            this.XYMap.BorderSize = 2;
            this.XYMap.CoordinateX = 0D;
            this.XYMap.CoordinateY = 0D;
            this.XYMap.DragEnabled = true;
            this.XYMap.GridSize = 25;
            this.XYMap.LineColor = System.Drawing.Color.White;
            this.XYMap.LineSize = 1;
            this.XYMap.Location = new System.Drawing.Point(0, 0);
            this.XYMap.MainLineColor = System.Drawing.Color.White;
            this.XYMap.MainLineSizeX = 2;
            this.XYMap.MainLineSizeY = 2;
            this.XYMap.Name = "XYMap";
            this.XYMap.PointColor = System.Drawing.Color.Orange;
            this.XYMap.PointDisplayStyle = _3Axes_Motor_Control.DSM_CustomUI.PointDisplayStyle.Plus;
            this.XYMap.PointSize = 20;
            this.XYMap.PointX = 50;
            this.XYMap.PointY = 50;
            this.XYMap.Size = new System.Drawing.Size(800, 450);
            this.XYMap.TabIndex = 0;
            this.XYMap.Text = "dsM_GridMap1";
            this.XYMap.MouseDown += new System.Windows.Forms.MouseEventHandler(this.XYMap_MouseDown);
            this.XYMap.MouseUp += new System.Windows.Forms.MouseEventHandler(this.XYMap_MouseUp);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // MapPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.XYMap);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MapPage";
            this.Text = "DSM Map";
            this.Load += new System.EventHandler(this.MapPage_Load);
            this.Resize += new System.EventHandler(this.MapPage_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private DSM_CustomUI.DSM_GridMap XYMap;
        private System.Windows.Forms.Timer timer1;
    }
}