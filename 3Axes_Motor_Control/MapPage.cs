using _3Axes_Motor_Control.DSM_CustomUI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _3Axes_Motor_Control.Axes_motor_control;

namespace _3Axes_Motor_Control
{
    public partial class MapPage : Form
    {
        private float _maxX = 0 ;
        private float _minX = 0 ;
        private float _maxY = 0;
        private float _minY = 0;

        public Action ShowMap;
        public int baseWidth;
        public int baseHeight;
        public DSM_CustomUI.DSM_GridMap DSM_XYMap
        {
            get { return XYMap; }
            set { XYMap = value; }
        }
        public float MaxX
        {
            get { return _maxX; }
            set { _maxX = value; }
        }
        public float MinX
        {
            get { return _minX; }
            set { _minX = value; }
        }
        public float MaxY
        {
            get { return _maxY; }
            set { _maxY = value; }
        }
        public float MinY
        {
            get { return _minY; }
            set { _minY = value; }
        }

        public MapPage()
        {
            InitializeComponent();
            XYMap.GridSize = 30;
            XYMap.BorderColor = MainBg;
            XYMap.MainLineColor = ForeGroundWhite;
            XYMap.LineColor = CardBg;
            XYMap.BackColor = DarkBg;
            XYMap.PointColor = orange;
            XYMap.PointX = 0;
            XYMap.PointY = 0;

            XYMap.PointClicked += _XYMap_Clicked;
            XYMap.Paint += XYMap_Paint;

            _mainPage = new Axes_motor_control();
        }

        private void XYMap_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                if (_scanPoints != null && _scanPoints.Count > 0)
                {
                    int total = _scanPoints.Count;
                    int groupSize = (int)Math.Ceiling(total / 9.0);

                    Color[] groupBgColors = new Color[]
                    {
            Color.FromArgb(242, 0, 43),
            Color.FromArgb(246, 64, 33),
            Color.FromArgb(249, 128, 22),
            Color.FromArgb(252, 192, 11),
            Color.FromArgb(255, 255, 0),
            Color.FromArgb(0, 204, 102),
            Color.FromArgb(73, 109, 219),
            Color.FromArgb(114, 9, 183),
            Color.FromArgb(160, 26, 125),
                    };

                    Color[] groupTextColors = new Color[]
                    {
            Color.White,
            Color.Black,
            Color.Black,
            Color.Black,
            Color.Black,
            Color.Black,
            Color.Black,
            Color.White,
            Color.White
                    };

                    for (int i = 0; i < _scanPoints.Count; i++)
                    {
                        var p = _scanPoints[i];

                        float worldX = (float)Map(p.X, _minX, _maxX, 0, XYMap.Width);
                        float worldY = (float)Map(p.Y, _maxY, _minY, 0, XYMap.Height);

                        string label = (i + 1).ToString();
                        Font font = new Font("CenturyGothic", 8, FontStyle.Bold);

                        SizeF textSize = e.Graphics.MeasureString(label, font);
                        float padding = 6f;
                        float rectWidth = textSize.Width + padding;
                        float rectHeight = 20;

                        float drawX = worldX - rectWidth / 2f;
                        float drawY = worldY - rectHeight / 2f;

                        int groupIndex = i / groupSize;
                        if (groupIndex >= groupBgColors.Length)
                            groupIndex = groupBgColors.Length - 1;
                        using (Brush bgBrush = new SolidBrush(groupBgColors[groupIndex]))
                        using (Brush textBrush = new SolidBrush(groupTextColors[groupIndex]))
                        using (StringFormat fmt = new StringFormat()
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        })
                        {
                            e.Graphics.FillRectangle(bgBrush, drawX, drawY, rectWidth, rectHeight);
                            e.Graphics.DrawString(label, font, textBrush,
                                new RectangleF(drawX, drawY, rectWidth, rectHeight), fmt);
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠️ Draw Error: " + ex.Message);
            }
        }

        private Axes_motor_control _mainPage;

        public void AddPointToMap(List<Point3D> newScanPoint, float minX, float maxX, float minY, float maxY)
        {
            _scanPoints = newScanPoint;
            _minX = minX;
            _maxX = maxX;
            _minY = minY;
            _maxY = maxY;

        }

        public List<Point3D> _scanPoints = new List<Point3D>(); 

        private void _XYMap_Clicked(object sender, EventArgs e)
        {
            Point mousePosition = this.PointToClient(Cursor.Position);
            if (_mainPage != null)
                _mainPage.XYMap_Clicked(mousePosition.X, XYMap.Width, mousePosition.Y, XYMap.Height);

            //XYMap.PointX = e.X;
            //XYMap.PointY = e.Y;
        }

        private void XYMap_MouseDown(object sender, MouseEventArgs e)
        {
            _mainPage.isDraggingMap = true;
        }

        private void XYMap_MouseUp(object sender, MouseEventArgs e)
        {
            _mainPage.isDraggingMap = false;

        }

        private void MapPage_Load(object sender, EventArgs e)
        {
            AutoChangeMapSize();

            this.BackColor = CardBg;

        }

        public void AutoChangeMapSize ()
        {
            int margin = 20;
            int minSize = 100;
            //int side = Math.Min(this.ClientSize.Width, this.ClientSize.Height) - margin;
            //side = Math.Max(side, minSize);

            //XYMap.Size = new Size(side, side);
            //XYMap.Location = new Point((this.ClientSize.Width - side) / 2, (this.ClientSize.Height - side) / 2);
            // available space inside the form after the margin
            if (baseWidth == 0 || baseHeight == 0)
                return;

            int availW = ClientSize.Width - margin;
            int availH = ClientSize.Height - margin;

            // scale factor that keeps the whole control visible
            float scale = Math.Min(
                (float)availW / baseWidth,
                (float)availH / baseHeight);

            // enforce an absolute minimum, if desired
            float minScale = Math.Max(
                (float)minSize / baseWidth,
                (float)minSize / baseHeight);

            scale = Math.Max(scale, minScale);

            // final size that preserves the original aspect ratio
            int newW = (int)(baseWidth * scale);
            int newH = (int)(baseHeight * scale);

            XYMap.Size = new Size(newW, newH);
            XYMap.Location = new Point(
                (ClientSize.Width - newW) / 2,
                (ClientSize.Height - newH) / 2);

        }

        private void MapPage_Resize(object sender, EventArgs e)
        {
            AutoChangeMapSize();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            ShowMap?.Invoke();
        }
    }
}
