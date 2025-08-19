using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using System.Drawing.Drawing2D;

namespace _3Axes_Motor_Control
{
    public partial class Axes_motor_control : Form
    {
        // UI Fields
        #region UI Fields

        public static Color ForeGroundWhite = ColorTranslator.FromHtml("#FFFFFF");
        public static Color MainBg = ColorTranslator.FromHtml("#393939");
        public static Color orange = ColorTranslator.FromHtml("#f1592a");
        public static Color GraySeconde = ColorTranslator.FromHtml("#3D3D3D");
        public static Color ForeGroundBlack = ColorTranslator.FromHtml("#000000");
        public static Color BtnDefaultBg = ColorTranslator.FromHtml("#222222");
        public static Color BtnPrimaryBg = ColorTranslator.FromHtml("#403E3A");
        public static Color CardBg = ColorTranslator.FromHtml("#464646");
        public static Color NavbarBg = ColorTranslator.FromHtml("#292727");
        public static Color BtnActiveBg = ColorTranslator.FromHtml("#ebe9fc");
        public static Color DarkBg = ColorTranslator.FromHtml("#222222");
        public static Color DashColor = ColorTranslator.FromHtml("#616161");
        public static Color BorderBtnBrown = ColorTranslator.FromHtml("#343434");
        public static Color BorderBtnWhite = ColorTranslator.FromHtml("#616161");
        public static Color EmergencyRed = ColorTranslator.FromHtml("#f92f60");
        public static Color ActiveColor = ColorTranslator.FromHtml("#00d26a");

        public static Color BtnColorBG = ColorTranslator.FromHtml("#000");


        public static int MarginYScreenXl = 24;
        public static int MarginYScreenLg = 12;
        public static int MainBorderRadius = 24;

        public static FontFamily CenturyGothic = new FontFamily("Century Gothic");
        Font FontSM = new Font(CenturyGothic, 8);
        Font FontMD = new Font(CenturyGothic, 10);
        Font FontLG = new Font(CenturyGothic, 12, FontStyle.Bold);
        Font FontXL = new Font(CenturyGothic, 14, FontStyle.Bold);


        #endregion
        // CONNECT PLC keyence
        SerialPort sp_main = new SerialPort();

        public List<Point3D> scanPoints = new List<Point3D>(); // Store points

        public List<Point3D> ScanPoints
        {
            get { return scanPoints; }
        }
        public class Point3D
        {
            public float X { get; set; }
            public float Y { get; set; }
            public float Z { get; set; }


            public Point3D(float x, float y, float z)
            {
                X = x;
                Y = y;
                Z = z;

            }
        }
        bool isRunning;
        bool isAutoRun;

        int tchPointNumber = 0;

        private bool isSerial;

        float minSpeed = 2; // Min speed of track bar (m/s)
        float maxSpeed = 10; // Max speed of track bar (m/s)
        float minWorkingDisX;
        float maxWorkingDisX;
        float minWorkingDisY;
        float maxWorkingDisY;
        float zWorkingDis;
        float zEncRes;
        float xEncRes;
        float yEncRes;
        string BitOrigin, BitStop, BitXCw, BitXCcw, BitYCw, BitYCcw, BitZCw, BitZCcw, BitPoint1, BitPoint2, BitPoint3, BitPoint4, BitPoint5, BitPoint6,
            BitSencor1, BitSencor2, BitSencor3, BitSencor4, BitSencor5, BitSencor6, BitSencor7, BitSencor8, BitFan1, BitFan2,
            BitPlay, BitAutoRun, BitClearError, BitStopAR, BitSetX, BitSetY, BitSetZ, BitGoBaseScan, BitInterLock1, BitUnlockSpeed , BitDisSL;
        int noXAxis, noYAxis, noZAxis;

        private Timer blinkTimer;

        public Axes_motor_control()
        {
            InitializeComponent();
            //timerCheckConnect.Enabled = true;
            blinkTimer = new Timer();
            blinkTimer.Interval = 1;
            blinkTimer.Tick += BlinkTimer_Tick;
            this.Size = new Size(750, 323);
            //this.Size = new Size(430, 323);

            tabPage1.BackColor = MainBg;
            PnlControlBar.BackColor = NavbarBg;
            BtnClose.BackColor = NavbarBg;
            BtnResize.BackColor = NavbarBg;
            BtnMini.BackColor = NavbarBg;
            PnlMainPage.BackColor = CardBg;
            PnlMainLeft.BackColor = CardBg;
            PnlMainRight.BackColor = CardBg;
            PbImgDevice.BackColor = CardBg;
            PnlNav.BackColor = MainBg;
            BtnHome.BackColor = MainBg;
            BtnControl.BackColor = MainBg;
            BtnSetting.BackColor = MainBg;
            BtnNav4.BackColor = MainBg;
            PnlActive.BackColor = MainBg;
            BtnActive.BackColor = MainBg;


            BtnConnect.BorderColor = orange;
            BtnConnect.BackColor = orange;
            BtnConnType.BorderColor = orange;

            PnlControlPage.BackColor = CardBg;

            BtnOrigin.BorderColor = BorderBtnBrown;
            BtnUp.BorderColor = BorderBtnBrown;
            BtnDown.BorderColor = BorderBtnBrown;
            BtnRight.BorderColor = BorderBtnBrown;
            BtnLeft.BorderColor = BorderBtnBrown;
            BtnUpRight.BorderColor = DashColor;
            BtnRightDown.BorderColor = DashColor;
            BtnDownLeft.BorderColor = DashColor;
            BtnLeftUp.BorderColor = DashColor;

            BtnOrigin.BackColor = BtnDefaultBg;
            BtnUp.BackColor = BtnDefaultBg;
            BtnUpRight.BackColor = BtnDefaultBg;
            BtnRight.BackColor = BtnDefaultBg;
            BtnRightDown.BackColor = BtnDefaultBg;
            BtnDown.BackColor = BtnDefaultBg;
            BtnDownLeft.BackColor = BtnDefaultBg;
            BtnLeft.BackColor = BtnDefaultBg;
            BtnLeftUp.BackColor = BtnDefaultBg;

            BtnXYUpSpeed.BorderColor = BorderBtnWhite;
            BtnXYDownSpeed.BorderColor = BorderBtnWhite;
            BtnXYUpSpeed.BackColor = BtnPrimaryBg;
            BtnXYDownSpeed.BackColor = BtnPrimaryBg;

            TbXYspeed.TrackColorLeft = orange;
            TbXYspeed.TrackColorRight = ForeGroundWhite;
            TbXYspeed.ValueChanged += TbXYspeed_ValueChanged;
            TbXYspeed.ThumbColor = orange;

            TbZControl.TrackColorLeft = orange;
            TbZControl.TrackColorRight = DarkBg;
            TbZControl.BorderColor = BtnPrimaryBg;
            TbZControl.BackColor = BorderBtnBrown;
            TbZControl.BorderInColor = DashColor;
            TbZControl.BorderSize = 3;
            TbZControl.BorderRadius = 36;
            TbZControl.ThumbSize = 40;
            TbZControl.VerticalReversed = true;
            TbZControl.Dock = DockStyle.Fill;
            TbZControl.ValueChanged += TbZControl_ValueChanged;
            TbZControl.MouseWheel += TbZControl_MouseWheel;

            BtnZUp.BackColor = BorderBtnBrown;
            BtnZDown.BackColor = BorderBtnBrown;

            System.Drawing.Drawing2D.GraphicsPath obj = new System.Drawing.Drawing2D.GraphicsPath();
            obj.AddEllipse(0, 0, 24, 24);
            Region rg = new Region(obj);
            BtnZDown.Region = rg;
            BtnZUp.Region = rg;


            PnlChangeSpeedArea.BackColor = CardBg;

            dataGridView1.CellValueChanged += dataGridView1_CellValueChanged;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("CenturyGothic", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.CellClick += DataGridView1_CellClick;
            dataGridView1.RowEnter += DataGridView1_RowEnter;
            LbShowMap.Location = new Point(PnlPointList.Width - LbShowMap.Width - 23, LbShowMap.Location.Y);

            LbXCoor.BackColor = CardBg;
            LbYCoor.BackColor = CardBg;
            LbZCoor.BackColor = CardBg;

            tabPage3.BackColor = CardBg;
            tabPage4.BackColor = CardBg;
            PnlScroll.BackColor = CardBg;
            BtnSave.BorderColor = orange;
            SetAllTextBox(this, DashColor);


            PnlDebugCol1.Controls.Add(Lb1Col1, 0, 0);
            PnlDebugCol1.SetColumnSpan(Lb1Col1, 2);
            PnlDebugCol1.Controls.Add(Lb2Col1, 0, 7);
            PnlDebugCol1.SetColumnSpan(Lb2Col1, 2);
            PnlDebugCol1.Controls.Add(Lb3Col1, 0, 10);
            PnlDebugCol1.SetColumnSpan(Lb3Col1, 2);

            PnlDebugCol2.Controls.Add(Lb1Col2, 0, 0);
            PnlDebugCol2.SetColumnSpan(Lb1Col2, 2);
            PnlDebugCol2.Controls.Add(Lb2Col2, 0, 7);
            PnlDebugCol2.SetColumnSpan(Lb2Col2, 2);
            PnlDebugCol2.Controls.Add(Lb3Col2, 0, 10);
            PnlDebugCol2.SetColumnSpan(Lb3Col2, 2);

            PnlDebugCol3.Controls.Add(Lb1Col3, 0, 0);
            PnlDebugCol3.SetColumnSpan(Lb1Col3, 2);
            PnlDebugCol3.Controls.Add(Lb2Col3, 0, 7);
            PnlDebugCol3.SetColumnSpan(Lb2Col3, 2);
            PnlDebugCol3.Controls.Add(Lb3Col3, 0, 10);
            PnlDebugCol3.SetColumnSpan(Lb3Col3, 2);

            //InitDebugValue();

            PnlNav.Width = 50;

            var tab = new TabPadding(tabDebug);
            tabBitSet.BackColor = CardBg;
            tabAuto.BackColor = CardBg;
            BtnRunScan.BackColor = orange;

        }
        public bool isDraggingMap = false;

        public class TabPadding : NativeWindow
        {
            private const int WM_PAINT = 0xF;

            private TabControl tabControl;

            public TabPadding(TabControl tc)
            {
                tabControl = tc;
                tabControl.Selected += new TabControlEventHandler(tabControl_Selected);
                AssignHandle(tc.Handle);
            }

            void tabControl_Selected(object sender, TabControlEventArgs e)
            {
                tabControl.Invalidate();
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                if (m.Msg == WM_PAINT)
                {
                    using (Graphics g = Graphics.FromHwnd(m.HWnd))
                    {

                        //Replace the outside white borders:
                        if (tabControl.Parent != null)
                        {
                            g.SetClip(new Rectangle(0, 0, tabControl.Width - 2, tabControl.Height - 1), CombineMode.Exclude);
                            using (SolidBrush sb = new SolidBrush(tabControl.Parent.BackColor))
                                g.FillRectangle(sb, new Rectangle(0,
                                                                  tabControl.ItemSize.Height + 2,
                                                                  tabControl.Width,
                                                                  tabControl.Height - (tabControl.ItemSize.Height + 2)));
                        }

                        //Replace the inside white borders:
                        if (tabControl.SelectedTab != null)
                        {
                            g.ResetClip();
                            Rectangle r = tabControl.SelectedTab.Bounds;
                            g.SetClip(r, CombineMode.Exclude);
                            using (SolidBrush sb = new SolidBrush(tabControl.SelectedTab.BackColor))
                                g.FillRectangle(sb, new Rectangle(r.Left - 3,
                                                                  r.Top - 1,
                                                                  r.Width + 4,
                                                                  r.Height + 3));
                        }
                    }
                }
            }
        }


        private void BlinkTimer_Tick(object sender, EventArgs e)
        {

            try
            {
                LbXCoor.Text = $"X: {ReadCMFromPLC("8830", noXAxis, 40) / xEncRes:F2} mm";
                LbYCoor.Text = $"Y: {ReadCMFromPLC("8830", noYAxis, 40) / yEncRes:F2} mm";
                LbZCoor.Text = $"Z: {ReadCMFromPLC("8830", noZAxis, 40) / zEncRes:F2} mm";

                float currentZCoor = ReadCMFromPLC("8830", noZAxis, 40) / zEncRes;
                currentZCoor = Map(currentZCoor, 0, -zWorkingDis, 0, 100);
                TbZControl.Value = (int)currentZCoor;

                float currentLineNo = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, "432");
                if (currentLineNo - 1 > scanLineNo & BtnRunScan.TextContent == "Stop")
                {
                    OnBitMR(BitStopAR);
                    BtnRunScan.TextContent = "Run";
                    BtnRunScan.BackColor = orange;
                }
                if (_mapPage != null && !isDraggingMap)
                {

                    _mapPage.DSM_XYMap.PointX = (int)Map(ReadCMFromPLC("8830", noXAxis, 40) / xEncRes, minWorkingDisX, maxWorkingDisX, 0, _mapPage.DSM_XYMap.Width);
                    _mapPage.DSM_XYMap.PointY = (int)Map(ReadCMFromPLC("8830", noYAxis, 40) / yEncRes, maxWorkingDisY, minWorkingDisY, 0, _mapPage.DSM_XYMap.Height);
                    if (scanPoints != null && scanPoints.Count > 0)
                    {
                        _mapPage.AddPointToMap(scanPoints, minWorkingDisX, maxWorkingDisX, minWorkingDisY, maxWorkingDisY);
                    }
                }


                isAxis1Com = axDBDeviceManager1.Devices[2].ValueRead == 0;
                isAxis2Com = axDBDeviceManager1.Devices[4].ValueRead == 0;
                isAxis3Com = axDBDeviceManager1.Devices[6].ValueRead == 0;

                isAxis1Run = axDBDeviceManager1.Devices[1].ValueRead == 0;
                isAxis2Run = axDBDeviceManager1.Devices[3].ValueRead == 0;
                isAxis3Run = axDBDeviceManager1.Devices[5].ValueRead == 0;


                if (isAxis1Run & isAxis2Run & isAxis3Run)
                    LbUseState.Text = "1";
                else
                    LbUseState.Text = "0";

                if (axDBDeviceManager1.Devices[7].ValueRead == 0)
                    LbActiveState.Text = "1";
                else
                    LbActiveState.Text = "2";
                if (axDBDeviceManager1.Devices[8].ValueRead == 0)
                    LbActiveState.Text = "3";
                else
                    LbActiveState.Text = "4";
                if (axDBDeviceManager1.Devices[9].ValueRead == 0)
                    LbActiveState.Text = "5";
                else
                    LbActiveState.Text = "6";
                if (axDBDeviceManager1.Devices[10].ValueRead == 0)
                    LbActiveState.Text = "7";
                else
                    LbActiveState.Text = "8";
                if (axDBDeviceManager1.Devices[11].ValueRead == 0)
                    LbActiveState.Text = "9";
                else
                    LbActiveState.Text = "10";
                if (axDBDeviceManager1.Devices[12].ValueRead == 0)
                    LbActiveState.Text = "11";
                else
                    LbActiveState.Text = "12";

                bool isAxis1Ori = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, "105") == 1;
                bool isAxis2Ori = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CR, "8504") == 1;
                bool isAxis3Ori = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, "305") == 1;

                if (!isAxis1Ori && !isAxis2Ori && !isAxis3Ori)
                {
                    BtnOrigin.Image = Properties.Resources.icon_home;
                    isOrigin = false;
                }
                else
                {
                    // Origining
                    isOrigin = true;
                    BtnOrigin.Image = Properties.Resources.icon_stop;
                }

                if (axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, "413") == 1)
                {
                    BtnPlay.Image = Properties.Resources.icon_pause;
                    isAutoRun = true;
                }
                else
                {
                    // Origining
                    isAutoRun = false;
                    BtnPlay.Image = Properties.Resources.icon_play;
                }

            }
            catch
            {

            }
        }

        #region UI control

        private void SetUpPLCSignals()
        {

            minWorkingDisX = string.IsNullOrEmpty(TbWorkDisX.Text) ? 0 : -int.Parse(TbWorkDisX.Text) / 2;
            maxWorkingDisX = string.IsNullOrEmpty(TbWorkDisX.Text) ? 0 : int.Parse(TbWorkDisX.Text) / 2;
            minWorkingDisY = string.IsNullOrEmpty(TbWorkDisY.Text) ? 0 : -int.Parse(TbWorkDisY.Text) / 2;
            maxWorkingDisY = string.IsNullOrEmpty(TbWorkDisY.Text) ? 0 : int.Parse(TbWorkDisY.Text) / 2;
            zWorkingDis = string.IsNullOrEmpty(TbWorkDisZ.Text) ? 0 : int.Parse(TbWorkDisZ.Text);
            xEncRes = string.IsNullOrEmpty(TbEncResX.Text) ? 0 : float.Parse(TbEncResX.Text) * 1000;
            yEncRes = string.IsNullOrEmpty(TbEncResY.Text) ? 0 : float.Parse(TbEncResY.Text) * 1000;
            zEncRes = string.IsNullOrEmpty(TbEncResZ.Text) ? 0 : float.Parse(TbEncResZ.Text) * 1000;
            minSpeed = string.IsNullOrEmpty(TbMinSpeed.Text) ? 0 : float.Parse(TbMinSpeed.Text);
            maxSpeed = string.IsNullOrEmpty(TbMaxSpeed.Text) ? 0 : float.Parse(TbMaxSpeed.Text);

            noXAxis = string.IsNullOrEmpty(TbNoXAxis.Text) ? 2 : int.Parse(TbNoXAxis.Text);
            noYAxis = string.IsNullOrEmpty(TbNoYAxis.Text) ? 3 : int.Parse(TbNoYAxis.Text);
            noZAxis = string.IsNullOrEmpty(TbNoZAxis.Text) ? 1 : int.Parse(TbNoZAxis.Text);
            BitPlay = TbPlay.Text;
            BitAutoRun = TbAutoRun.Text;
            BitOrigin = TbOrigin.Text;
            BitStop = TbStop.Text;
            BitXCw = TbXCw.Text;
            BitXCcw = TbXCcw.Text;
            BitYCw = TbYCw.Text;
            BitYCcw = TbYCcw.Text;
            BitZCw = TbZCw.Text;
            BitZCcw = TbZCcw.Text;
            BitPoint1 = TbPoint1.Text;
            BitPoint2 = TbPoint2.Text;
            BitPoint3 = TbPoint3.Text;
            BitPoint4 = TbPoint4.Text;
            BitPoint5 = TbPoint5.Text;
            BitPoint6 = TbPoint6.Text;
            BitSencor1 = TbSencor1.Text;
            BitSencor2 = TbSencor2.Text;
            BitSencor3 = TbSencor3.Text;
            BitSencor4 = TbSencor4.Text;
            BitSencor5 = TbSencor5.Text;
            BitSencor6 = TbSencor6.Text;
            BitSencor7 = TbSencor7.Text;
            BitSencor8 = TbSencor8.Text;
            BitFan1 = TbFan1.Text;
            BitFan2 = TbFan2.Text;
            BitStopAR = TbStopAR.Text;
            BitGoBaseScan = TbGoBaseScan.Text;
            BitDisSL = TbDisSL.Text;
            BitInterLock1 = TbInterLock.Text;

            BitClearError = TbClearE.Text;

            ActBAxis1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
            ActBFan1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
            ActBAxis2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
            ActBFan2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
            ActBAxis3.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
            ActBLock.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
        }


        private void LoadListToTable()
        {
            dataGridView1.Rows.Clear();

            for (int i = 0; i < scanPoints.Count; i++)
            {
                var pt = scanPoints[i];
                dataGridView1.Rows.Add(i + 1, pt.X, pt.Y, pt.Z);
            }
        }

        private void LoadConfigToList(string filePath)
        {
            scanPoints.Clear();

            var lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = lines[i].Split(new[] { ',', ';', '\t' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length >= 3 &&
                    float.TryParse(parts[0], out float x) &&
                    float.TryParse(parts[1], out float y) &&
                    float.TryParse(parts[2], out float z))
                {
                    scanPoints.Add(new Point3D(x, y, z));
                }
            }
        }
        private void UpdateScanPointsFromGrid()
        {
            scanPoints.Clear();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                try
                {
                    double x = Convert.ToDouble(row.Cells[1].Value);
                    double y = Convert.ToDouble(row.Cells[2].Value);
                    double z = Convert.ToDouble(row.Cells[3].Value);

                    scanPoints.Add(new Point3D((float)x, (float)y, (float)z));
                }
                catch
                {
                    continue;
                }
            }
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            UpdateScanPointsFromGrid();
        }
        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tchPointNumber = e.RowIndex;
            }
        }
        private void DataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tchPointNumber = e.RowIndex;
            }
        }

        private void BtnNew_Click(object sender, EventArgs e)
        {
            scanPoints.Clear();
            dataGridView1.Rows.Clear();
        }
        public void AddToGridData(float x, float y, float z)
        {
            var point = new Point3D(x, y, z);
            scanPoints.Add(point);

            int rowIndex = dataGridView1.Rows.Add();
            dataGridView1.Rows[rowIndex].Cells[0].Value = scanPoints.Count; // Position
            dataGridView1.Rows[rowIndex].Cells[1].Value = x;
            dataGridView1.Rows[rowIndex].Cells[2].Value = y;
            dataGridView1.Rows[rowIndex].Cells[3].Value = z;
        }

        private void TbXYspeed_ValueChanged(object sender, EventArgs e)
        {
            if (isSpeedChange)
                return;

            float currentSpeed = ((TbXYspeed.Value / (float)100 * (maxSpeed - minSpeed)) + minSpeed);
            WriteCMToPLC("8818", currentSpeed * xEncRes, noXAxis, 40);
            WriteCMToPLC("8818", currentSpeed * yEncRes, noYAxis, 40);

            TbSpeedX.Text = currentSpeed.ToString("");
            TbSpeedY.Text = currentSpeed.ToString("");
            TbSpeedZ.Text = (ReadCMFromPLC("8818", noZAxis, 40) / zEncRes).ToString("");
        }

        private void BtnZUp_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitZCw);
        }

        private void BtnZUp_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitZCw);

        }

        private void BtnZDown_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitZCcw);

        }

        private void BtnZDown_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitZCcw);

        }

        private void TbZControl_ValueChanged(object sender, EventArgs e)
        {

        }

        private void TbZControl_MouseWheel(object sender, MouseEventArgs e)
        {
            //OnBitMR(BitStop);
            //OffBitMR(BitStop);
            //float currentZCoor = Map(TbZControl.Value, 0, 100, 0, -zWorkingDis); // Map to range of Working distance (mm)
            //WriteCMToPLC("8020", currentZCoor * zEncRes, noZAxis, 200);
            //OnBitMR(BitZMouse2);
            //OffBitMR(BitZMouse2);
        }

        private void SetAllButtonBackgroundWithHover(Control parent, Color normalColor, Color hoverColor, Panel panelExclude)
        {
            foreach (Control control in parent.Controls)
            {
                if (control == panelExclude)
                    continue;

                if (control is Button btn)
                {
                    btn.BackColor = normalColor;

                    btn.MouseEnter -= (s, e) => { };
                    btn.MouseLeave -= (s, e) => { };

                    btn.MouseEnter += (s, e) => { btn.BackColor = hoverColor; };
                    btn.MouseLeave += (s, e) => { btn.BackColor = normalColor; };
                }

                if (control.HasChildren)
                {
                    SetAllButtonBackgroundWithHover(control, normalColor, hoverColor, panelExclude);
                }
            }
        }

        private void SetAllTextBox(Control parent, Color borderColor)
        {
            foreach (Control control in parent.Controls)
            {

                if (control is DSM_CustomUI.DSM_TextBox textBox)
                {
                    textBox.BorderColor = borderColor;

                }

                if (control.HasChildren)
                {
                    SetAllTextBox(control, borderColor);
                }
            }
        }

        public float ExtractNumber(string input)
        {
            string numberPart = input.Replace("X:", "")
                                      .Replace("Y:", "")
                                      .Replace("Z:", "")
                                      .Replace("mm", "")
                                      .Trim();

            if (float.TryParse(numberPart, out float result))
                return result;
            else
                return 0;
        }
        private void SavePointsToCsvWithDialog()
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "CSV Files (*.csv)|*.csv";
                saveFileDialog.Title = "Save Points to CSV File";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    SavePointsToCsv(saveFileDialog.FileName); // Pass the chosen file path to the method
                }
            }
        }
        private void SavePointsToCsv(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("X,Y,Z"); // Add a header row
                foreach (var point in scanPoints)
                {
                    writer.WriteLine($"{point.X},{point.Y},{point.Z}");
                }
            }
            MessageBox.Show("Config file saved successfully!");
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            AddToGridData(ExtractNumber(LbXCoor.Text), ExtractNumber(LbYCoor.Text), ExtractNumber(LbZCoor.Text));
        }

        private void BtnLoadConfig_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadConfigToList(ofd.FileName);
                    LoadListToTable();
                }
            }
        }

        private void BtnSaveConfig_Click(object sender, EventArgs e)
        {
            SavePointsToCsvWithDialog();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            UpdateScanPointsFromGrid();
            LoadListToTable();
            tchPointNumber = 0;
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {


        }

        public void PlayTchMode(int x, int xwidth, int y, int yheight)
        {
        }

        public void XYMap_Clicked(int x, int xwidth, int y, int yheight)
        {
            //OnBitMR(BitStop);
            //OffBitMR(BitStop);
            //float posX = Map(x, 0, xwidth, minWorkingDisX, maxWorkingDisX);
            //float posY = Map(y, 0, yheight, minWorkingDisY, maxWorkingDisY);

            //WriteCMToPLC(BitPoint1, posX * xEncRes, noXAxis, 200);
            //WriteCMToPLC(BitPoint1, posY * yEncRes, noYAxis, 200);
            //OnBitMR(BitPlay);
            //OffBitMR(BitPlay);
        }

        private void BtnPlay_MouseDown(object sender, MouseEventArgs e)
        {
            if (isAutoRun)
                OnBitMR(BitStop);
            else
            {
                if (tchPointNumber < 0 || tchPointNumber >= scanPoints.Count)
                    return;

                if (LbUseState.Text == "1")
                {
                    dataGridView1.ClearSelection();

                    dataGridView1.Rows[tchPointNumber].Selected = true;

                    dataGridView1.FirstDisplayedScrollingRowIndex = tchPointNumber;

                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, "8835", 2);
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, "8875", 2);
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, "8915", 8);

                    WriteCMToPLC(BitPoint1, scanPoints[tchPointNumber].X * xEncRes, noXAxis, 200);
                    WriteCMToPLC(BitPoint1, scanPoints[tchPointNumber].Y * yEncRes, noYAxis, 200);
                    WriteCMToPLC(BitPoint1, scanPoints[tchPointNumber].Z * zEncRes, noZAxis, 200);
                    if (scanPoints[tchPointNumber].Z < -6)
                        WriteCMToPLC("8070", (scanPoints[tchPointNumber].Z + 5) * zEncRes, noZAxis, 200);
                    else
                        WriteCMToPLC("8070", scanPoints[tchPointNumber].Z * zEncRes, noZAxis, 200);

                    OnBitMR(BitPlay);
                    tchPointNumber++;
                }
            }
        }

        private void BtnPlay_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitPlay);
            OffBitMR(BitStop);
        }



        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (axDBCommManager1.Active)
            {
                try
                {
                    DisConnetPLCKVCom();
                    BtnConnect.TextContent = "Connect";
                    BtnConnect.BackColor = orange;
                    blinkTimer.Enabled = false;
                }
                catch
                {

                }
            }
            else
            {
                string input = axDBCommManager1.Peer;

                if (input.Contains("COM"))
                {
                    isSerial = true;
                }
                try
                {
                    if (!isSerial)
                        ConnetPLCKVCom();
                    else
                        ConnectPLCHotLink();

                    LoadDefaultValues();

                }
                catch (Exception ex)
                {
                    blinkTimer.Stop();
                    MessageBox.Show("Connection Failed: " + ex.Message, "Error",
    MessageBoxButtons.RetryCancel, MessageBoxIcon.Error,
    MessageBoxDefaultButton.Button1);
                }
            }


        }
        private void DisConnetPLCKVCom()
        {
            axDBCommManager1.Disconnect();
            axDBTriggerManager1.Active = false;
            axDBTriggerManager2.Active = false;

        }
        private void ConnetPLCKVCom()
        {
            axDBCommManager1.Connect();
            axDBTriggerManager1.Active = true;
            axDBTriggerManager2.Active = true;

        }
        private void ConnectPLCHotLink()
        {
            sp_main.Open();
            sp_main.Write("CR\r");
        }

        private bool isAxis1Com = false;
        private bool isAxis2Com = false;
        private bool isAxis3Com = false;
        private bool isAxis1Run = false;
        private bool isAxis2Run = false;
        private bool isAxis3Run = false;


        private void axDBDeviceManager1_BeforeRead(object sender, EventArgs e)
        {
            try
            {


            }
            catch (Exception)
            {

                //MessageBox.Show("Read Data Failed", "Error");
                Console.WriteLine("Read Data Failed");
            }
        }

        private void Axes_motor_control_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("CenturyGothic", 10, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            PnlScroll.Width = 660;
            PnlScroll.Location = new Point(0, 0);
            timer1.Enabled = true;

            CreateDefaultDataFile();

            SetUpPLCSignals();
            
        }

        private void dsM_Button6_Click(object sender, EventArgs e)
        {
            axDBCommManager1.CommPeer();
        }


        private void BtnHome_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            PnlNav1.BackColor = orange;
            PnlNav2.BackColor = MainBg;
            PnlNav3.BackColor = MainBg;
            PnlNav4.BackColor = MainBg;
        }

        private void BtnControl_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            PnlNav1.BackColor = MainBg;
            PnlNav2.BackColor = orange;
            PnlNav3.BackColor = MainBg;
            PnlNav4.BackColor = MainBg;
        }

        private void BtnSetting_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 2;
            PnlNav1.BackColor = MainBg;
            PnlNav2.BackColor = MainBg;
            PnlNav3.BackColor = orange;
            PnlNav4.BackColor = MainBg;

        }

        private void BtnDebug_Click(object sender, EventArgs e)
        {
            //using (LoginPage loginForm = new LoginPage())
            //{
            //    var result = loginForm.ShowDialog();

            //    if (result == DialogResult.OK)
            //    {
            //        tabControl1.SelectedIndex = 3;
            //        PnlNav1.BackColor = MainBg;
            //        PnlNav2.BackColor = MainBg;
            //        PnlNav3.BackColor = MainBg;
            //        PnlNav4.BackColor = orange;
            //    }
            //    else
            //    {
            //    }
            //}
            tabControl1.SelectedIndex = 3;
            PnlNav1.BackColor = MainBg;
            PnlNav2.BackColor = MainBg;
            PnlNav3.BackColor = MainBg;
            PnlNav4.BackColor = orange;
        }


        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private bool isMaxSize = true;
        private void BtnResize_Click(object sender, EventArgs e)
        {
            if (isMaxSize)
            {
                this.Size = new Size(430, 323);
                BtnResize.Image = Properties.Resources.icon_maxscreen;
            }
            else
            {
                this.Size = new Size(750, 323);
                BtnResize.Image = Properties.Resources.icon_minscreen;
            }
            isMaxSize = !isMaxSize;

        }

        private bool isDragging = false;
        private Point startPoint;
        private void Nav_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            startPoint = new Point(e.X, e.Y);
        }
        private void Nav_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point newPoint = PointToScreen(new Point(e.X, e.Y));
                this.Location = new Point(newPoint.X - startPoint.X, newPoint.Y - startPoint.Y);
            }
        }
        private void Nav_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }
        private void LbShowMap_MouseEnter(object sender, EventArgs e)
        {
            LbShowMap.ForeColor = orange;
        }

        private void LbShowMap_MouseLeave(object sender, EventArgs e)
        {
            LbShowMap.ForeColor = ForeGroundWhite;

        }
        #endregion

        #region PLC Function

        private void tbReadSpeed()
        {
            float startXYSpeed = ReadCMFromPLC("8818", noXAxis, 40) / xEncRes;
            startXYSpeed = Map(startXYSpeed, minSpeed, maxSpeed, 0, 100);
            TbXYspeed.Value = (int)startXYSpeed;
        }

        private void OnBitMR(string bitAddress)
        {
            try
            {
                if (isSerial)
                    return;
                else
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, bitAddress, 1);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                //MessageBox.Show($"Error writing to PLC: {bitAddress} {ex.Message}",
                //                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OffBitMR(string bitAddress)
        {
            try
            {
                if (isSerial)
                    return;
                else
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, bitAddress, 0);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                //MessageBox.Show($"Error writing to PLC: {bitAddress} {ex.Message}",
                //                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WriteDMToPLC(string lowerWord, string upperWord, float value)
        {
            try
            {
                // Convert the float value to a 32-bit integer representation
                int intValue = BitConverter.ToInt32(BitConverter.GetBytes(value), 0);

                // Split the 32-bit integer into two 16-bit words
                int lower = intValue & 0xFFFF;       // Lower 16 bits
                int upper = (intValue >> 16) & 0xFFFF; // Upper 16 bits


                if (isSerial)
                    return;
                else
                {
                    // Write the lower word to the lower address
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, lowerWord, lower);

                    // Write the upper word to the upper address
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, upperWord, upper);
                }

            }
            catch (Exception ex)
            {

            }

        }
        private float ReadDMFromPLC(string bitAdress)
        {
            try
            {
                string lowerWord = bitAdress;
                string upperWord = (int.Parse(bitAdress) + 1).ToString();

                // Read the two 16-bit unsigned words from the PLC.
                // In this example, lowerWord holds the high-order bits,
                // and upperWord holds the low-order bits.
                int lower = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, lowerWord);
                int upper = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, upperWord);

                // Combine the two 16-bit words into a single 32-bit integer (Big-Endian order)
                int intValue = (upper << 16) | (lower & 0xFFFF);

                // Convert the 32-bit integer to a byte array
                byte[] bytes = BitConverter.GetBytes(intValue);

                // Convert the byte array to a float
                float floatValue = BitConverter.ToSingle(bytes, 0);

                return floatValue;
            }
            catch (Exception ex)
            {
                return 0;
            }

        }

        private void BtnOrigin_Click(object sender, EventArgs e)
        {

        }

        private void LbUseState_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel13_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(axDBDeviceManager1.Devices[8].ValueRead.ToString());

        }

        private void LbActiveState_TextChanged(object sender, EventArgs e)
        {
            if (axDBDeviceManager1.Devices[7].ValueRead == 0)
                ActBAxis1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;
            else
                ActBAxis1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            if (axDBDeviceManager1.Devices[8].ValueRead == 0)
                ActBAxis2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;
            else
                ActBAxis2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            if (axDBDeviceManager1.Devices[9].ValueRead == 0)
                ActBAxis3.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;
            else
                ActBAxis3.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;

            if (axDBDeviceManager1.Devices[10].ValueRead == 1)
                ActBFan1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBFan1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;
            if (axDBDeviceManager1.Devices[11].ValueRead == 1)
                ActBFan2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBFan2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;


            if (axDBDeviceManager1.Devices[12].ValueRead == 1)
                ActBLXPo.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBLXPo.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;

            if (axDBDeviceManager1.Devices[13].ValueRead == 1)
                ActBXNe.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBXNe.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;
            if (axDBDeviceManager1.Devices[14].ValueRead == 1)

                ActBYPo.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBYPo.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;

            if (axDBDeviceManager1.Devices[15].ValueRead == 1)
                ActBYNe.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBYNe.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;

            if (axDBDeviceManager1.Devices[16].ValueRead == 1)
                ActBZPo.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBZPo.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;

            if (axDBDeviceManager1.Devices[17].ValueRead == 1)
                ActBZNe.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBZNe.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;

            if (axDBDeviceManager1.Devices[18].ValueRead == 1)
                ActBLock.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Emergency;
            else
                ActBLock.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Active;

            if (axDBDeviceManager1.Devices[19].ValueRead == 1)
            {
                isSpeedChange = true;
                float startXYSpeed = ReadCMFromPLC("8818", noXAxis, 40) / xEncRes;
                startXYSpeed = Map(startXYSpeed, minSpeed, maxSpeed, 0, 100);
                TbXYspeed.Value = (int)startXYSpeed;
            }
            else
                isSpeedChange = false;



        }
        bool isSpeedChange = false;
        bool isOrigin = false;
        private void LbClearE_MouseEnter(object sender, EventArgs e)
        {
            LbClearE.ForeColor = orange;
        }

        private void LbClearE_Click(object sender, EventArgs e)
        {

        }

        private void LbClearSpeed_MouseEnter(object sender, EventArgs e)
        {
            LbClearSpeed.ForeColor = orange;
        }

        private void LbClearSpeed_MouseLeave(object sender, EventArgs e)
        {
            LbClearSpeed.ForeColor = ForeGroundWhite;

        }

        private void LbClearSpeed_Click(object sender, EventArgs e)
        {
            TbSpeedX.Text = "10";
            TbSpeedY.Text = "10";
            TbSpeedZ.Text = "10";
            TbSpeedPX.Text = "4";
            TbSpeedPY.Text = "4";
            TbSpeedPZ.Text = "4";
            //TbDecX.Text = "4";
            //TbDecY.Text = "4";
            //TbDecZ.Text = "4";

            WriteCMToPLC("8818", float.Parse(TbSpeedX.Text) * xEncRes, noXAxis, 40);
            WriteCMToPLC("8818", float.Parse(TbSpeedY.Text) * yEncRes, noYAxis, 40);
            WriteCMToPLC("8818", float.Parse(TbSpeedZ.Text) * zEncRes, noZAxis, 40);

            //WriteCM32ToPLC((int.Parse(BitPoint1) + 2).ToString(), float.Parse(TbSpeedPX.Text) * xEncRes, noXAxis, 200);
            //WriteCM32ToPLC((int.Parse(BitPoint1) + 2).ToString(), float.Parse(TbSpeedPY.Text) * yEncRes, noYAxis, 200);
            //WriteCM32ToPLC((int.Parse(BitPoint1) + 2).ToString(), float.Parse(TbSpeedPZ.Text) * zEncRes, noZAxis, 200);

            //WriteCM32ToPLC((int.Parse(BitPoint1) + 3).ToString(), float.Parse(TbDecX.Text) * xEncRes, noXAxis, 200);
            //WriteCM32ToPLC((int.Parse(BitPoint1) + 3).ToString(), float.Parse(TbDecY.Text) * yEncRes, noYAxis, 200);
            //WriteCM32ToPLC((int.Parse(BitPoint1) + 3).ToString(), float.Parse(TbDecZ.Text) * zEncRes, noZAxis, 200);

            WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), float.Parse(TbSpeedX.Text) * xEncRes, noXAxis, 200);
            WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), float.Parse(TbSpeedY.Text) * yEncRes, noYAxis, 200);
            WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), float.Parse(TbSpeedZ.Text) * zEncRes, noZAxis, 200);

        }

        private void TbSpeedX_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }

                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * xEncRes;
                WriteCMToPLC("8818", valueToWrite, noXAxis, 40);
                WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), valueToWrite, noXAxis, 200);
            }
        }

        private void TbAccX_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedPX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float coorValue))
                {
                    return;
                }

                if (coorValue > maxWorkingDisX)
                {
                    MessageBox.Show($"Value cannot exceed {maxWorkingDisX}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (coorValue < minWorkingDisX)
                {
                    MessageBox.Show($"Value must be at least {minWorkingDisX}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                float currentCoorX = ReadCMFromPLC("8830", noXAxis, 40);
                float currentCoorY = ReadCMFromPLC("8830", noYAxis, 40);
                float currentCoorZ = ReadCMFromPLC("8830", noZAxis, 40);

                WriteCMToPLC(BitPoint1, currentCoorX, noXAxis, 200);
                WriteCMToPLC(BitPoint1, currentCoorY, noYAxis, 200);
                WriteCMToPLC(BitPoint1, currentCoorZ, noZAxis, 200);
            }

        }

        private void TbSpeedY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * yEncRes;
                WriteCMToPLC("8818", valueToWrite, noYAxis, 40);
                WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), valueToWrite, noYAxis, 200);
            }
        }

        private void TbAccY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedPY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * yEncRes;
                WriteCM32ToPLC("8816", valueToWrite, noYAxis, 40);
                WriteCM32ToPLC((int.Parse(BitPoint1) + 2).ToString(), valueToWrite, noYAxis, 200);
            }
        }

        private void TbSpeedZ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedZ.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * zEncRes;
                WriteCMToPLC("8818", valueToWrite, noZAxis, 40);
                WriteCMToPLC(BitPoint1, valueToWrite, noZAxis, 200);
                WriteCMToPLC((int.Parse(BitPoint2) + 4).ToString(), valueToWrite, noZAxis, 200);

            }
        }

        private void TbAccZ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedPZ.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * zEncRes;
                WriteCM32ToPLC("8816", valueToWrite, noZAxis, 40);
                WriteCM32ToPLC((int.Parse(BitPoint1) + 2).ToString(), valueToWrite, noZAxis, 200);
            }
        }

        private void LbClearE_MouseLeave(object sender, EventArgs e)
        {
            LbClearE.ForeColor = ForeGroundWhite;

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (TbZControl.Value == 0)
            {
                BtnZUp.Visible = false;
            }
            else
            {
                BtnZUp.Visible = true;
            }
            if (TbZControl.Value == 100)
            {
                BtnZDown.Visible = false;
            }
            else
            {
                BtnZDown.Visible = true;
            }
            if (!axDBCommManager1.Active)
            {
                BtnActive.Image = Properties.Resources.icon_circle;
                ActBAxis1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
                ActBFan1.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
                ActBAxis2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
                ActBFan2.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
                ActBAxis3.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;
                ActBLock.State = DSM_CustomUI.DSM_ActiveButton.ButtonState.Normal;

            }
            else
            {

                BtnActive.Image = Properties.Resources.icon_circle_active;
            }

        }

        private void timerCheckConnect_Tick(object sender, EventArgs e)
        {
            if (!axDBCommManager1.Active)
            {
                DisConnetPLCKVCom();
                BtnConnect.TextContent = "Connect";
                BtnConnect.BackColor = orange;
                BtnActive.Image = Properties.Resources.icon_circle;

                string input = axDBCommManager1.Peer;

                if (input.Contains("COM"))
                {
                    isSerial = true;
                }
                try
                {
                    if (!isSerial)
                        ConnetPLCKVCom();
                    else
                        ConnectPLCHotLink();

                    LoadDefaultValues();

                }
                catch (Exception ex)
                {
                    blinkTimer.Stop();
                    DisConnetPLCKVCom();

                }
            }
        }

        bool isInterLockOpen = false;

        private void LoadDefaultValues()
        {
            try
            {
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CR, (8402 + (noXAxis - 1) * 100).ToString());
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CR, (8402 + (noYAxis - 1) * 100).ToString());
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CR, (8402 + (noZAxis - 1) * 100).ToString());
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitFan1);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitFan2);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor1);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor2);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor3);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor4);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor5);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor6);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor7);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitSencor8);
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, "101");
                axDBDeviceManager1.Devices.Add(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, "412");


                blinkTimer.Start();

                float startZCoor = ReadCMFromPLC("8830", noZAxis, 40) / zEncRes;
                startZCoor = Map(startZCoor, 0, -zWorkingDis, 0, 100);
                TbZControl.Value = (int)startZCoor;

                float startXYSpeed = ReadCMFromPLC("8818", noXAxis, 40) / xEncRes;
                TbXYspeed.Value = (int)Map(startXYSpeed, minSpeed, maxSpeed, 0, 100);
                TbSpeedX.Text = startXYSpeed.ToString("");
                TbSpeedY.Text = startXYSpeed.ToString("");
                TbSpeedZ.Text = (ReadCMFromPLC("8818", noZAxis, 40) / zEncRes).ToString("");

                float startXSpeedPoint = ReadCMFromPLC((int.Parse(BitPoint1) + 4).ToString(), noXAxis, 200) / xEncRes;
                TbSpeedPX.Text = startXSpeedPoint.ToString("F2");
                float startYSpeedPoint = ReadCMFromPLC((int.Parse(BitPoint1) + 4).ToString(), noYAxis, 200) / yEncRes;
                TbSpeedPY.Text = startYSpeedPoint.ToString("F2");
                TbSpeedPZ.Text = (ReadCMFromPLC((int.Parse(BitPoint1) + 4).ToString(), noZAxis, 200) / zEncRes).ToString("F2");

                BtnConnect.TextContent = "Disconnect";
                BtnConnect.BackColor = EmergencyRed;


                TbStep.Text = (ReadCMFromPLC(int.Parse(BitPoint5).ToString(), noXAxis, 200) / xEncRes).ToString("F2");
                TbScanY.Text = (ReadCMFromPLC(int.Parse(BitPoint5).ToString(), noYAxis, 200) / yEncRes).ToString("F2");

                TbARSpeedX.Text = (ReadCMFromPLC((int.Parse(BitPoint5) + 4).ToString(), noXAxis, 200) / xEncRes).ToString("F2");
                TbARSpeedY.Text = (ReadCMFromPLC((int.Parse(BitPoint5) + 4).ToString(), noYAxis, 200) / yEncRes).ToString("F2");

                TbARAccX.Text = (ReadCM32FromPLC((int.Parse(BitPoint5) + 2).ToString(), noXAxis, 200) / xEncRes).ToString("F2");
                TbARAccY.Text = (ReadCM32FromPLC((int.Parse(BitPoint5) + 2).ToString(), noYAxis, 200) / yEncRes).ToString("F2");

                TbARDecX.Text = (ReadCM32FromPLC((int.Parse(BitPoint5) + 3).ToString(), noXAxis, 200) / xEncRes).ToString("F2");
                TbARDecY.Text = (ReadCM32FromPLC((int.Parse(BitPoint5) + 3).ToString(), noYAxis, 200) / yEncRes).ToString("F2");

                if (axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, BitInterLock1) == 1)
                {
                    // locking
                    isInterLockOpen = false;
                    BtnInterLock.Image = Properties.Resources.icon_lock1;
                    BtnInterLock.TextContent = "  Close Interlock";
                }
                else
                {
                    isInterLockOpen = true;
                    BtnInterLock.Image = Properties.Resources.icon_unlock1;
                    BtnInterLock.TextContent = "  Open Interlock";
                }

                CbLenSpeed.SelectedIndex = 0;

            }
            catch
            {

            }
        }
        int scanLineNo;
        private void TbScanX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbScanX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float coorValue))
                {
                    return;
                }

                if (coorValue > maxWorkingDisX)
                {
                    MessageBox.Show($"Value cannot exceed {maxWorkingDisX}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (coorValue < minWorkingDisX)
                {
                    MessageBox.Show($"Value must be at least {minWorkingDisX}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!float.TryParse(TbStep.Text, out float step))
                {
                    return;
                }
                scanLineNo = (int)Math.Abs(coorValue / step);
                float currentCoorX = ReadCMFromPLC("8830", noXAxis, 40);
                float currentCoorY = ReadCMFromPLC("8830", noYAxis, 40);
                float currentCoorZ = ReadCMFromPLC("8830", noZAxis, 40);

                WriteCMToPLC(BitPoint2, currentCoorX, noXAxis, 200);
                WriteCMToPLC(BitPoint2, currentCoorY, noYAxis, 200);
                WriteCMToPLC(BitPoint2, currentCoorZ, noZAxis, 200);
            }
        }

        private void TbScanY_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbScanY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float coorValue))
                {
                    return;
                }

                float currentCoorX = ReadCMFromPLC("8830", noXAxis, 40);
                float currentCoorY = ReadCMFromPLC("8830", noYAxis, 40);
                float currentCoorZ = ReadCMFromPLC("8830", noZAxis, 40);

                float valueToWrite = coorValue * yEncRes + currentCoorY;

                if (coorValue + currentCoorY / yEncRes > maxWorkingDisY)
                {
                    MessageBox.Show($"Value cannot exceed {maxWorkingDisY}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (coorValue + currentCoorY / yEncRes < minWorkingDisY)
                {
                    MessageBox.Show($"Value must be at least {minWorkingDisY}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                WriteCMToPLC(BitPoint2, currentCoorX, noXAxis, 200);
                WriteCMToPLC(BitPoint2, currentCoorY, noYAxis, 200);
                WriteCMToPLC(BitPoint2, currentCoorZ, noZAxis, 200);

                WriteCMToPLC(BitPoint5, valueToWrite, noYAxis, 200);
                WriteCMToPLC(BitPoint6, currentCoorY, noYAxis, 200);

            }
        }

        private void TbARSpeedX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbARSpeedX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * xEncRes;
                WriteCMToPLC((int.Parse(BitPoint5) + 4).ToString(), valueToWrite, noXAxis, 200);
                WriteCMToPLC((int.Parse(BitPoint6) + 4).ToString(), valueToWrite, noXAxis, 200);
            }
        }

        private void TbARAccX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbARAccX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * xEncRes;
                WriteCM32ToPLC((int.Parse(BitPoint5) + 2).ToString(), valueToWrite, noXAxis, 200);
                WriteCM32ToPLC((int.Parse(BitPoint6) + 2).ToString(), valueToWrite, noXAxis, 200);
            }
        }

        private void TbARDecX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbARDecX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * xEncRes;
                WriteCM32ToPLC((int.Parse(BitPoint5) + 3).ToString(), valueToWrite, noXAxis, 200);
                WriteCM32ToPLC((int.Parse(BitPoint6) + 3).ToString(), valueToWrite, noXAxis, 200);

            }
        }

        private void TbARSpeedY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbARSpeedY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * yEncRes;
                WriteCMToPLC((int.Parse(BitPoint5) + 4).ToString(), valueToWrite, noYAxis, 200);
                WriteCMToPLC((int.Parse(BitPoint6) + 4).ToString(), valueToWrite, noYAxis, 200);
            }
        }

        private void TbARAccY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbARAccY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * yEncRes;
                WriteCM32ToPLC((int.Parse(BitPoint5) + 2).ToString(), valueToWrite, noYAxis, 200);
                WriteCM32ToPLC((int.Parse(BitPoint6) + 2).ToString(), valueToWrite, noYAxis, 200);
            }
        }

        private void TbARDecY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbARDecY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * yEncRes;
                WriteCM32ToPLC((int.Parse(BitPoint5) + 2).ToString(), valueToWrite, noYAxis, 200);
                WriteCM32ToPLC((int.Parse(BitPoint6) + 2).ToString(), valueToWrite, noYAxis, 200);
            }
        }

        private void TbSetX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSetX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float coorValue))
                {
                    return;
                }

                if (coorValue > maxWorkingDisX)
                {
                    MessageBox.Show($"Value cannot exceed {maxWorkingDisX}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (coorValue < minWorkingDisX)
                {
                    MessageBox.Show($"Value must be at least {minWorkingDisX}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = coorValue * xEncRes;
                WriteCMToPLC("8824", valueToWrite, noXAxis, 40);
                OnBitCR("8004", noXAxis, 100);
                OffBitCR("8004", noXAxis, 100);

            }
        }

        private void TbSetY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSetY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float coorValue))
                {
                    return;
                }

                if (coorValue > maxWorkingDisY)
                {
                    MessageBox.Show($"Value cannot exceed {maxWorkingDisY}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (coorValue < minWorkingDisY)
                {
                    MessageBox.Show($"Value must be at least {minWorkingDisY}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = coorValue * yEncRes;
                WriteCMToPLC("8824", valueToWrite, noYAxis, 40);
                OnBitCR("8004", noYAxis, 100);
                OffBitCR("8004", noYAxis, 100);

            }
        }

        private void TbSetZ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSetZ.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float coorValue))
                {
                    return;
                }

                if (coorValue > 0)
                {
                    MessageBox.Show($"Value cannot exceed {0}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (coorValue < -zWorkingDis)
                {
                    MessageBox.Show($"Value must be at least {-zWorkingDis}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = coorValue * zEncRes;
                WriteCMToPLC("8824", valueToWrite, noZAxis, 40);
                WriteCMToPLC("8824", valueToWrite, noZAxis, 40);
                OnBitCR("8004", noZAxis, 100);
                OffBitCR("8004", noZAxis, 100);

            }
        }

        private void BtnGoScanHome_Click(object sender, EventArgs e)
        {
            OnBitMR(BitGoBaseScan);
            OffBitMR(BitGoBaseScan);

        }


        private void BtnRunScan_Click(object sender, EventArgs e)
        {
            if (BtnRunScan.TextContent == "Run")
            {
                OnBitMR(BitAutoRun);
                BtnRunScan.BackColor = EmergencyRed;
                BtnRunScan.TextContent = "Stop";
            }
            else
            {
                OnBitMR(BitStopAR);
                BtnRunScan.BackColor = orange;
                BtnRunScan.TextContent = "Run";
            }


        }

        private void BtnRunScan_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void BtnInterLock_Click(object sender, EventArgs e)
        {
            isInterLockOpen = !isInterLockOpen;
            if (isInterLockOpen)
            {
                OnBitMR(BitInterLock1);
                BtnInterLock.Image = Properties.Resources.icon_lock1;
                BtnInterLock.TextContent = "  Close Interlock";
            }
            else
            {
                OffBitMR(BitInterLock1);
                BtnInterLock.Image = Properties.Resources.icon_unlock1;
                BtnInterLock.TextContent = "  Open Interlock";
            }
        }

        private void TbSpeedPX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedPX.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * xEncRes;
                WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), valueToWrite, noXAxis, 200);
            }
        }

        private void TbSpeedPY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedPY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * xEncRes;
                WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), valueToWrite, noYAxis, 200);
            }
        }

        private void TbSpeedPZ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbSpeedPY.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float speedValue))
                {
                    return;
                }
                if (speedValue > maxSpeed)
                {
                    MessageBox.Show($"Value cannot exceed {maxSpeed}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (speedValue < minSpeed)
                {
                    MessageBox.Show($"Value must be at least {minSpeed}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                float valueToWrite = speedValue * xEncRes;
                WriteCMToPLC((int.Parse(BitPoint1) + 4).ToString(), valueToWrite, noZAxis, 200);
            }
        }
        private static Dictionary<string, string> errorMessages = new Dictionary<string, string>();
        private static Dictionary<string, string> controlConfig = new Dictionary<string, string>();
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Config files (*.csv;*.txt)|*.csv;*.txt|All files (*.*)|*.*";
            ofd.Title = "Select Config";
            if (ofd.ShowDialog() != DialogResult.OK)
                return;
            string filePath = ofd.FileName;
            //string filePath = "config.txt";


            if (!File.Exists(filePath))
            {
                MessageBox.Show("Configuration file not found.");
                return;
            }
            LoadControlConfig(filePath);
        }

        private void LoadControlConfig(string filePath)
        {
            try
            {

                string[] linesControl = File.ReadAllLines(filePath);
                controlConfig.Clear(); // Clear old data if reloading

                foreach (string lineControl in linesControl)
                {
                    if (string.IsNullOrWhiteSpace(lineControl))
                        continue;

                    // Expect format: key: value
                    string[] keyValue = lineControl.Split(new char[] { ':' }, 2);
                    if (keyValue.Length != 2)
                        continue;

                    string key = keyValue[0].Trim();
                    string value = keyValue[1].Trim();

                    controlConfig[key] = value;
                    // Check and assign only position keys.
                    // Bits control axis
                    if (key.Equals("X CW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbXCw.Text = value;
                    }
                    else if (key.Equals("X CCW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbXCcw.Text = value;
                    }
                    else if (key.Equals("Y CW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbYCw.Text = value;
                    }
                    else if (key.Equals("Y CCW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbYCcw.Text = value;
                    }
                    else if (key.Equals("Z CW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbZCw.Text = value;
                    }
                    else if (key.Equals("Z CCW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbZCcw.Text = value;
                    }
                    // Bits Main
                    else if (key.Equals("Origin", StringComparison.OrdinalIgnoreCase))
                    {
                        TbOrigin.Text = value;
                    }
                    else if (key.Equals("Stop", StringComparison.OrdinalIgnoreCase))
                    {
                        TbStop.Text = value;
                    }
                    //Bits control
                    else if (key.Equals("Bit Play Point to point", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPlay.Text = value;
                    }
                    else if (key.Equals("Bit clear error", StringComparison.OrdinalIgnoreCase))
                    {
                        TbClearE.Text = value;
                    }
                    else if (key.Equals("Bit Auto run", StringComparison.OrdinalIgnoreCase))
                    {
                        TbAutoRun.Text = value;
                    }
                    else if (key.Equals("Bit Stop Auto run", StringComparison.OrdinalIgnoreCase))
                    {
                        TbStopAR.Text = value;
                    }
                    else if (key.Equals("Bit Go Base Scan", StringComparison.OrdinalIgnoreCase))
                    {
                        TbGoBaseScan.Text = value;
                    }
                    else if (key.Equals("Bit Disable Soft Limit", StringComparison.OrdinalIgnoreCase))
                    {
                        TbDisSL.Text = value;
                    }
                    else if (key.Equals("Bit unlock interlock", StringComparison.OrdinalIgnoreCase))
                    {
                        TbInterLock.Text = value;
                    }

                    // Bits teaching in-out
                    else if (key.Equals("Bit point 1", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint1.Text = value;
                    }
                    else if (key.Equals("Bit point 2", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint2.Text = value;
                    }
                    else if (key.Equals("Bit point 3", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint3.Text = value;
                    }
                    else if (key.Equals("Bit point 4", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint4.Text = value;
                    }
                    else if (key.Equals("Bit point 5", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint5.Text = value;
                    }
                    else if (key.Equals("Bit point 6", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint6.Text = value;
                    }



                    else if (key.Equals("Fan 1", StringComparison.OrdinalIgnoreCase))
                    {
                        TbFan1.Text = value;
                    }
                    else if (key.Equals("Fan 2", StringComparison.OrdinalIgnoreCase))
                    {
                        TbFan2.Text = value;
                    }
                    else if (key.Equals("Limit X+", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor1.Text = value;
                    }
                    else if (key.Equals("Limit X-", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor2.Text = value;
                    }
                    else if (key.Equals("Limit Y+", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor3.Text = value;
                    }
                    else if (key.Equals("Limit Y-", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor4.Text = value;
                    }
                    else if (key.Equals("Limit Z+", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor5.Text = value;
                    }
                    else if (key.Equals("Limit Z-", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor6.Text = value;
                    }
                    else if (key.Equals("InterLock", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor7.Text = value;
                    }
                    else if (key.Equals("Bit sencor 8", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor8.Text = value;
                    }


                    // ASSEMBLE SETTINGS
                    else if (key.Equals("Encoder resolution X", StringComparison.OrdinalIgnoreCase))
                    {
                        TbEncResX.Text = value;
                    }
                    else if (key.Equals("Encoder resolution Y", StringComparison.OrdinalIgnoreCase))
                    {
                        TbEncResY.Text = value;
                    }
                    else if (key.Equals("Working distance of X axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbWorkDisX.Text = value;
                    }
                    else if (key.Equals("Working distance of Y axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbWorkDisY.Text = value;
                    }
                    else if (key.Equals("Min speed X-Y", StringComparison.OrdinalIgnoreCase))
                    {
                        TbMinSpeed.Text = value;
                    }
                    else if (key.Equals("Max speed X-Y", StringComparison.OrdinalIgnoreCase))
                    {
                        TbMaxSpeed.Text = value;
                    }
                    else if (key.Equals("Encoder resolution Z", StringComparison.OrdinalIgnoreCase))
                    {
                        TbEncResZ.Text = value;
                    }
                    else if (key.Equals("Working distance of Z", StringComparison.OrdinalIgnoreCase))
                    {
                        TbWorkDisZ.Text = value;
                    }
                    else if (key.Equals("Number of X Axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbNoXAxis.Text = value;
                    }
                    else if (key.Equals("Number of Y Axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbNoYAxis.Text = value;
                    }
                    if (key.Equals("Number of Z Axis", StringComparison.OrdinalIgnoreCase))
                        TbNoZAxis.Text = value;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading configuration: " + ex.Message);
            }
        }

        private void HandleMessEr(int res)
        {
            string trigger = res.ToString();
            if (errorMessages.TryGetValue(trigger, out string message))
            {
                string currentTime = DateTime.Now.ToString("M/d/yy HH:mm:ss");
                DgvLog.Rows.Insert(0, 0, currentTime, trigger, message);
                for (int i = 0; i < DgvLog.Rows.Count; i++)
                {
                    DgvLog.Rows[i].Cells[0].Value = i + 1;
                }
                string logLine = $"{currentTime},{trigger},{message}";
                File.AppendAllText(FileLog, logLine + Environment.NewLine);

                //string logLine = $"{DgvLog.Rows.Count},{currentTime},{trigger},{message}";
                //string filePath = FileLog;

                //// Step 1: Read existing content
                //string existingContent = File.Exists(filePath) ? File.ReadAllText(filePath) : "";

                //// Step 2: Prepend new log line
                //string newContent = logLine + Environment.NewLine + existingContent;

                //// Step 3: Write updated content back to file
                //File.WriteAllText(filePath, newContent);

                if (res < 2000)
                {
                    DialogResult result = MessageBox.Show($"Device operating parameters are out of range. Click to confirm acknowledgment.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (result == DialogResult.OK)
                    {
                        OnBitMR(BitClearError);
                    }
                    OffBitMR(BitClearError);
                }
                else if (res < 3000)
                {
                    DialogResult result = MessageBox.Show($"Device operating parameters are out of range. Click to confirm acknowledgment!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    if (result == DialogResult.OK)
                    {
                        OnBitMR(BitClearError);
                    }
                    OffBitMR(BitClearError);
                }
                else
                {
                    DialogResult result = MessageBox.Show($"Device operating parameters are out of range. Click to confirm acknowledgment!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    if (result == DialogResult.OK)
                    {
                        OnBitMR(BitClearError);
                    }
                    OffBitMR(BitClearError);
                }

            }
            else
            {
                MessageBox.Show($"No message configured for trigger: {trigger}");
            }
        }


        public static string FileLog = "history_error.csv"; // Or .csv

        public void CreateDefaultDataFile()
        {
            if (!File.Exists(FileLog))
            {
                using (var writer = new StreamWriter(FileLog))
                {
                    writer.WriteLine("No,DateTime,Error Code,Error Message"); // default header
                }
            }

            string filePath = "config.txt";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Configuration file not found.");
                return;
            }

            if (!File.Exists(filePathControlConfig))
            {
                MessageBox.Show("Configuration file for control not found.");
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(filePath);
                errorMessages.Clear(); // Clear old data if reloading

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] keyValue = line.Split(new char[] { ':' }, 2);
                    if (keyValue.Length != 2)
                        continue;

                    string key = keyValue[0].Trim();
                    string value = keyValue[1].Trim();

                    errorMessages[key] = value;
                }
                // control config

                string[] linesControl = File.ReadAllLines(filePathControlConfig);
                controlConfig.Clear(); // Clear old data if reloading

                foreach (string lineControl in linesControl)
                {
                    if (string.IsNullOrWhiteSpace(lineControl))
                        continue;

                    // Expect format: key: value
                   string[] keyValue = lineControl.Split(new char[] { ':' }, 2);
                    if (keyValue.Length != 2)
                        continue;
                    
                    string key = keyValue[0].Trim();
                    string value = keyValue[1].Trim();

                    controlConfig[key] = value;
                    // Check and assign only position keys.
                    // Bits control axis
                    if (key.Equals("X CW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbXCw.Text = value;
                    }
                    else if (key.Equals("X CCW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbXCcw.Text = value;
                    }
                    else if (key.Equals("Y CW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbYCw.Text = value;
                    }
                    else if (key.Equals("Y CCW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbYCcw.Text = value;
                    }
                    else if (key.Equals("Z CW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbZCw.Text = value;
                    }
                    else if (key.Equals("Z CCW", StringComparison.OrdinalIgnoreCase))
                    {
                        TbZCcw.Text = value;
                    }
                    // Bits Main
                    else if (key.Equals("Origin", StringComparison.OrdinalIgnoreCase))
                    {
                        TbOrigin.Text = value;
                    }
                    else if (key.Equals("Stop", StringComparison.OrdinalIgnoreCase))
                    {
                        TbStop.Text = value;
                    }
                    //Bits control
                    else if (key.Equals("Bit Play Point to point", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPlay.Text = value;
                    }
                    else if (key.Equals("Bit clear error", StringComparison.OrdinalIgnoreCase))
                    {
                        TbClearE.Text = value;
                    }
                    else if (key.Equals("Bit Auto run", StringComparison.OrdinalIgnoreCase))
                    {
                        TbAutoRun.Text = value;
                    }
                    else if (key.Equals("Bit Stop Auto run", StringComparison.OrdinalIgnoreCase))
                    {
                        TbStopAR.Text = value;
                    }
                    else if (key.Equals("Bit Go Base Scan", StringComparison.OrdinalIgnoreCase))
                    {
                        TbGoBaseScan.Text = value;
                    }
                    else if (key.Equals("Bit Disable Soft Limit", StringComparison.OrdinalIgnoreCase))
                    {
                        TbDisSL.Text = value;
                    }
                    else if (key.Equals("Bit unlock interlock", StringComparison.OrdinalIgnoreCase))
                    {
                        TbInterLock.Text = value;
                    }

                    // Bits teaching in-out
                    else if (key.Equals("Bit point 1", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint1.Text = value;
                    }
                    else if (key.Equals("Bit point 2", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint2.Text = value;
                    }
                    else if (key.Equals("Bit point 3", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint3.Text = value;
                    }
                    else if (key.Equals("Bit point 4", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint4.Text = value;
                    }
                    else if (key.Equals("Bit point 5", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint5.Text = value;
                    }
                    else if (key.Equals("Bit point 6", StringComparison.OrdinalIgnoreCase))
                    {
                        TbPoint6.Text = value;
                    }



                    else if (key.Equals("Fan 1", StringComparison.OrdinalIgnoreCase))
                    {
                        TbFan1.Text = value;
                    }
                    else if (key.Equals("Fan 2", StringComparison.OrdinalIgnoreCase))
                    {
                        TbFan2.Text = value;
                    }
                    else if (key.Equals("Limit X+", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor1.Text = value;
                    }
                    else if (key.Equals("Limit X-", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor2.Text = value;
                    }
                    else if (key.Equals("Limit Y+", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor3.Text = value;
                    }
                    else if (key.Equals("Limit Y-", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor4.Text = value;
                    }
                    else if (key.Equals("Limit Z+", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor5.Text = value;
                    }
                    else if (key.Equals("Limit Z-", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor6.Text = value;
                    }
                    else if (key.Equals("InterLock", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor7.Text = value;
                    }
                    else if (key.Equals("Bit sencor 8", StringComparison.OrdinalIgnoreCase))
                    {
                        TbSencor8.Text = value;
                    }


                    // ASSEMBLE SETTINGS
                    else if (key.Equals("Encoder resolution X", StringComparison.OrdinalIgnoreCase))
                    {
                        TbEncResX.Text = value;
                    }
                    else if (key.Equals("Encoder resolution Y", StringComparison.OrdinalIgnoreCase))
                    {
                        TbEncResY.Text = value;
                    }
                    else if (key.Equals("Working distance of X axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbWorkDisX.Text = value;
                    }
                    else if (key.Equals("Working distance of Y axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbWorkDisY.Text = value;
                    }
                    else if (key.Equals("Min speed X-Y", StringComparison.OrdinalIgnoreCase))
                    {
                        TbMinSpeed.Text = value;
                    }
                    else if (key.Equals("Max speed X-Y", StringComparison.OrdinalIgnoreCase))
                    {
                        TbMaxSpeed.Text = value;
                    }
                    else if (key.Equals("Encoder resolution Z", StringComparison.OrdinalIgnoreCase))
                    {
                        TbEncResZ.Text = value;
                    }
                    else if (key.Equals("Working distance of Z", StringComparison.OrdinalIgnoreCase))
                    {
                        TbWorkDisZ.Text = value;
                    }
                    else if (key.Equals("Number of X Axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbNoXAxis.Text = value;
                    }
                    else if (key.Equals("Number of Y Axis", StringComparison.OrdinalIgnoreCase))
                    {
                        TbNoYAxis.Text = value;
                    }
                    if (key.Equals("Number of Z Axis", StringComparison.OrdinalIgnoreCase))
                       TbNoZAxis.Text = value;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading configuration: " + ex.Message);
            }
        }
        string filePathControlConfig = "controlConfig.txt";

        public void SaveControlConfigToFile()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePathControlConfig, false)) // overwrite
                {
                    // Axis controls
                    writer.WriteLine($"X CW: {TbXCw.Text}");
                    writer.WriteLine($"X CCW: {TbXCcw.Text}");
                    writer.WriteLine($"Y CW: {TbYCw.Text}");
                    writer.WriteLine($"Y CCW: {TbYCcw.Text}");
                    writer.WriteLine($"Z CW: {TbZCw.Text}");
                    writer.WriteLine($"Z CCW: {TbZCcw.Text}");

                    // Main bits
                    writer.WriteLine($"Origin: {TbOrigin.Text}");
                    writer.WriteLine($"Stop: {TbStop.Text}");

                    // Control bits
                    writer.WriteLine($"Bit Play Point to point: {TbPlay.Text}");
                    writer.WriteLine($"Bit clear error: {TbClearE.Text}");
                    writer.WriteLine($"Bit Auto run: {TbAutoRun.Text}");
                    writer.WriteLine($"Bit Stop Auto run: {TbStopAR.Text}");
                    writer.WriteLine($"Bit Go Base Scan: {TbGoBaseScan.Text}");
                    writer.WriteLine($"Bit Disable Soft Limit: {TbDisSL.Text}");
                    writer.WriteLine($"Bit unlock interlock: {TbInterLock.Text}");

                    // Teaching points
                    writer.WriteLine($"Bit point 1: {TbPoint1.Text}");
                    writer.WriteLine($"Bit point 2: {TbPoint2.Text}");
                    writer.WriteLine($"Bit point 3: {TbPoint3.Text}");
                    writer.WriteLine($"Bit point 4: {TbPoint4.Text}");
                    writer.WriteLine($"Bit point 5: {TbPoint5.Text}");
                    writer.WriteLine($"Bit point 6: {TbPoint6.Text}");

                    // Sensors
                    writer.WriteLine($"Fan 1: {TbFan1.Text}");
                    writer.WriteLine($"Fan 2: {TbFan2.Text}");
                    writer.WriteLine($"Limit X+: {TbSencor1.Text}");
                    writer.WriteLine($"Limit X-: {TbSencor2.Text}");
                    writer.WriteLine($"Limit Y+: {TbSencor3.Text}");
                    writer.WriteLine($"Limit Y-: {TbSencor4.Text}");
                    writer.WriteLine($"Limit Z+: {TbSencor5.Text}");
                    writer.WriteLine($"Limit Z-: {TbSencor6.Text}");
                    writer.WriteLine($"InterLock: {TbSencor7.Text}");
                    writer.WriteLine($"Bit sencor 8: {TbSencor8.Text}");

                    // Assemble Settings
                    writer.WriteLine($"Encoder resolution X: {TbEncResX.Text}");
                    writer.WriteLine($"Encoder resolution Y: {TbEncResY.Text}");
                    writer.WriteLine($"Working distance of X axis: {TbWorkDisX.Text}");
                    writer.WriteLine($"Working distance of Y axis: {TbWorkDisY.Text}");
                    writer.WriteLine($"Min speed X-Y: {TbMinSpeed.Text}");
                    writer.WriteLine($"Max speed X-Y: {TbMaxSpeed.Text}");
                    writer.WriteLine($"Encoder resolution Z: {TbEncResZ.Text}");
                    writer.WriteLine($"Working distance of Z: {TbWorkDisZ.Text}");
                    writer.WriteLine($"Number of X Axis: {TbNoXAxis.Text}");
                    writer.WriteLine($"Number of Y Axis: {TbNoYAxis.Text}");
                    writer.WriteLine($"Number of Z Axis: {TbNoZAxis.Text}");
                }

                MessageBox.Show("Configuration saved successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving configuration: " + ex.Message);
            }
        }


        private void axDBTriggerManager2_Fire(object sender, AxDATABUILDERAXLibLB._IDBTriggerEvents_FireEvent e)
        {

            try
            {
                int res = axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_DM, "2000");
                if (res > 0)
                    HandleMessEr(res);
            }
            catch
            {

            }
        }

        private void label80_Click(object sender, EventArgs e)
        {
            //OpenFileDialog ofd = new OpenFileDialog();
            //ofd.Filter = "Config files (*.csv;*.txt)|*.csv;*.txt|All files (*.*)|*.*";
            //ofd.Title = "Select Config";
            //if (ofd.ShowDialog() != DialogResult.OK)
            //    return;
            //string filePath = ofd.FileName;
            ////string filePath = "config.txt";
            //FileLog = filePath;

            //if (!File.Exists(filePath))
            //{
            //    MessageBox.Show("Configuration file not found.");
            //    return;
            //}

        }

        private void LbClearE_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitClearError);
        }

        private void LbClearE_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitClearError);

        }

        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void BtnMini_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }


        private void cBDisSL_CheckedChanged(object sender, EventArgs e)
        {
            if (cBDisSL.Checked)
                OnBitMR(BitDisSL);
            else
                OffBitMR(BitDisSL);

        }

        private void CbLenSpeed_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CbLenSpeed.SelectedIndex == 0)
            {
                minSpeed = string.IsNullOrEmpty(TbMinSpeed.Text) ? 0 : float.Parse(TbMinSpeed.Text);
                maxSpeed = string.IsNullOrEmpty(TbMaxSpeed.Text) ? 0 : float.Parse(TbMaxSpeed.Text);
            }
            // 5x
            if (CbLenSpeed.SelectedIndex == 1)
            {
                minSpeed = 0.4F;
                maxSpeed = 8;
            }
            // 10x
            if (CbLenSpeed.SelectedIndex == 2)
            {
                minSpeed = 0.2F;
                maxSpeed = 4F;
            }
            // 20x
            if (CbLenSpeed.SelectedIndex == 3)
            {
                minSpeed = 0.1F;
                maxSpeed = 2F;
            }
            // 50x
            if (CbLenSpeed.SelectedIndex == 4)
            {
                minSpeed = 0.05F;
                maxSpeed = 1F;
            }
            // 100x
            if (CbLenSpeed.SelectedIndex == 5)
            {
                minSpeed = 0.025F;
                maxSpeed = 0.5F;
            }
            // 150x
            if (CbLenSpeed.SelectedIndex == 6)
            {
                minSpeed = 0.0125F;
                maxSpeed = 0.25F;
            }

        }

        private void BtnRunScan_MouseUp(object sender, MouseEventArgs e)
        {
        }

        private void BtnXYDownSpeed_Click(object sender, EventArgs e)
        {
            if (isSpeedChange)
                return;
            if (TbXYspeed.Value < 5)
                return;
            TbXYspeed.Value -= 5;
            float currentSpeed = (TbXYspeed.Value / (float)100 * (maxSpeed - minSpeed)) + minSpeed; // Map to range of speed
            WriteCMToPLC("8818", currentSpeed * xEncRes, noXAxis, 40); // Write speed value in register
            WriteCMToPLC("8818", currentSpeed * yEncRes, noYAxis, 40); // Write speed value in register
            
            TbSpeedX.Text = currentSpeed.ToString("");
            TbSpeedY.Text = currentSpeed.ToString("");
            TbSpeedZ.Text = (ReadCMFromPLC("8818", noZAxis, 40) / zEncRes).ToString("");
        }

        private void TbStep_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                string input = TbStep.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                if (!float.TryParse(input, out float coorValue))
                {
                    return;
                }

                if (coorValue > maxWorkingDisX)
                {
                    MessageBox.Show($"Value cannot exceed {maxWorkingDisX}.", "Value Too High",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (coorValue < minWorkingDisX)
                {
                    MessageBox.Show($"Value must be at least {minWorkingDisX}.", "Value Too Low",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                float currentCoorX = ReadCMFromPLC("8830", noXAxis, 40);
                float currentCoorY = ReadCMFromPLC("8830", noYAxis, 40);
                float currentCoorZ = ReadCMFromPLC("8830", noZAxis, 40);

                WriteCMToPLC(BitPoint2, currentCoorX, noXAxis, 200);
                WriteCMToPLC(BitPoint2, currentCoorY, noYAxis, 200);
                WriteCMToPLC(BitPoint2, currentCoorZ, noZAxis, 200);

                float valueToWrite = coorValue * xEncRes;
                WriteCMToPLC(BitPoint5, valueToWrite, noXAxis, 200);
                WriteCMToPLC(BitPoint6, valueToWrite, noXAxis, 200);
            }
        }

        private void TbStopAR__TextChange(object sender, EventArgs e)
        {

        }

        private void BtnXYUpSpeed_Click(object sender, EventArgs e)
        {
            if (isSpeedChange)
                return;
            if (TbXYspeed.Value > 95)
                return;
            TbXYspeed.Value += 5;
            float currentSpeed = (TbXYspeed.Value / (float)100 * (maxSpeed - minSpeed)) + minSpeed; // Map to range of speed
            WriteCMToPLC("8818", currentSpeed * xEncRes, noXAxis, 40); // Write speed value in register
            WriteCMToPLC("8818", currentSpeed * yEncRes, noYAxis, 40); // Write speed value in register

            TbSpeedX.Text = currentSpeed.ToString("");
            TbSpeedY.Text = currentSpeed.ToString("");
            TbSpeedZ.Text = (ReadCMFromPLC("8818", noZAxis, 40) / zEncRes).ToString("");
        }

        private float ReadCMFromPLC(string bitAdress, int noAxis = 1, int gap = 0)
        {
            try
            {
                string lowerWord = bitAdress;
                string upperWord = (int.Parse(bitAdress) + 1).ToString();

                if (noAxis != 1 && noAxis != 2 && noAxis != 3)
                    throw new ArgumentException("noAxis must be 1, 2, or 3 only.");

                if (noAxis == 2)
                {
                    lowerWord = (int.Parse(lowerWord) + gap).ToString();
                    upperWord = (int.Parse(upperWord) + gap).ToString();
                }
                else if (noAxis == 3)
                {
                    lowerWord = (int.Parse(lowerWord) + gap * 2).ToString();
                    upperWord = (int.Parse(upperWord) + gap * 2).ToString();
                }
                // Read the two 16-bit unsigned words from the PLC.
                // In this example, lowerWord holds the high-order bits,
                // and upperWord holds the low-order bits.
                ushort lower = ushort.Parse(axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, lowerWord).ToString());
                ushort upper = ushort.Parse(axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, upperWord).ToString());

                // Combine the two 16-bit words into a single 32-bit unsigned integer.
                float combined = (upper << 16) | lower;

                // Convert the 32-bit integer's bit pattern to a float.
                float result = BitConverter.ToSingle(BitConverter.GetBytes(combined), 0);

                return result;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        private float ReadCM32FromPLC(string bitAdress, int noAxis = 1, int gap = 0)
        {
            try
            {
                string lowerWord = bitAdress;

                if (noAxis != 1 && noAxis != 2 && noAxis != 3)
                    throw new ArgumentException("noAxis must be 1, 2, or 3 only.");

                if (noAxis == 2)
                {
                    lowerWord = (int.Parse(lowerWord) + gap).ToString();
                }
                else if (noAxis == 3)
                {
                    lowerWord = (int.Parse(lowerWord) + gap * 2).ToString();
                }

                if (isSerial)
                    return 0;

                // Read the 32-bit signed integer from the PLC.
                int intValue = int.Parse(axDBCommManager1.ReadDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, lowerWord).ToString());

                // Interpret that integer as a float (bitwise reinterpretation).
                byte[] bytes = BitConverter.GetBytes(intValue);
                float result = BitConverter.ToSingle(bytes, 0);

                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return 0;
            }
        }


        private void OnBitCR(string bitAdress, int noAxis = 1, int gap = 0)
        {
            try
            {
                string bitWord = bitAdress;
                if (noAxis != 1 && noAxis != 2 && noAxis != 3)
                    throw new ArgumentException("noAxis must be 1, 2, or 3 only.");

                if (noAxis == 2)
                {
                    bitWord = (int.Parse(bitWord) + gap).ToString();
                }
                else if (noAxis == 3)
                {
                    bitWord = (int.Parse(bitWord) + gap * 2).ToString();
                }

                if (isSerial)
                    return;
                else
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CR, bitWord, 1);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                //MessageBox.Show($"Error writing to PLC: {bitAddress} {ex.Message}",
                //                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OffBitCR(string bitAdress, int noAxis = 1, int gap = 0)
        {
            try
            {
                string bitWord = bitAdress;
                if (noAxis != 1 && noAxis != 2 && noAxis != 3)
                    throw new ArgumentException("noAxis must be 1, 2, or 3 only.");

                if (noAxis == 2)
                {
                    bitWord = (int.Parse(bitWord) + gap).ToString();
                }
                else if (noAxis == 3)
                {
                    bitWord = (int.Parse(bitWord) + gap * 2).ToString();
                }

                if (isSerial)
                    return;
                else
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CR, bitWord, 0);
            }
            catch (Exception ex)
            {
                // Notify the user of an error
                //MessageBox.Show($"Error writing to PLC: {bitAddress} {ex.Message}",
                //                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void WriteCMToPLC(string bitAdress, float value, int noAxis = 1, int gap = 0)
        {
            try
            {
                string lowerWord = bitAdress;
                string upperWord = (int.Parse(bitAdress) + 1).ToString();

                if (noAxis != 1 && noAxis != 2 && noAxis != 3)
                    throw new ArgumentException("noAxis must be 1, 2, or 3 only.");

                if (noAxis == 2)
                {
                    lowerWord = (int.Parse(lowerWord) + gap).ToString();
                    upperWord = (int.Parse(upperWord) + gap).ToString();
                }
                else if (noAxis == 3)
                {
                    lowerWord = (int.Parse(lowerWord) + gap * 2).ToString();
                    upperWord = (int.Parse(upperWord) + gap * 2).ToString();
                }

                // Convert the float value to a 32-bit signed integer.
                // Here we use Math.Round to round the float value; 
                // you could also use a simple cast ((int)value) if you prefer truncation.
                int intValue = (int)Math.Round(value);

                // Split the 32-bit integer into two 16-bit words.
                // The lower 16 bits:
                int lower = intValue & 0xFFFF;
                // The upper 16 bits:
                int upper = (intValue >> 16) & 0xFFFF;
                if (isSerial)
                    return;
                else
                {
                    // Write the lower 16-bit word to the PLC address given by lowerWord.
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, lowerWord, lower);
                    // Write the upper 16-bit word to the PLC address given by upperWord.
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, upperWord, upper);
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void WriteCM32ToPLC(string bitAdress, float value, int noAxis = 1, int gap = 0)
        {
            try
            {
                string lowerWord = bitAdress;

                if (noAxis != 1 && noAxis != 2 && noAxis != 3)
                    throw new ArgumentException("noAxis must be 1, 2, or 3 only.");

                if (noAxis == 2)
                {
                    lowerWord = (int.Parse(lowerWord) + gap).ToString();
                }
                else if (noAxis == 3)
                {
                    lowerWord = (int.Parse(lowerWord) + gap * 2).ToString();
                }

                // Convert the float value to a 32-bit signed integer.
                // Here we use Math.Round to round the float value; 
                // you could also use a simple cast ((int)value) if you prefer truncation.
                int intValue = (int)value;

                if (isSerial)
                    return;
                else
                {
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_CM, lowerWord, intValue);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void WriteMRToPLC(string lowerWord, string upperWord, float value)
        {
            try
            {
                // Convert the float value to a 32-bit signed integer.
                // Here we use Math.Round to round the float value; 
                // you could also use a simple cast ((int)value) if you prefer truncation.
                int intValue = (int)Math.Round(value);

                // Split the 32-bit integer into two 16-bit words.
                // The lower 16 bits:
                int lower = intValue & 0xFFFF;
                // The upper 16 bits:
                int upper = (intValue >> 16) & 0xFFFF;
                if (isSerial)
                    return;
                else
                {
                    // Write the lower 16-bit word to the PLC address given by lowerWord.
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, lowerWord, lower);
                    // Write the upper 16-bit word to the PLC address given by upperWord.
                    axDBCommManager1.WriteDevice(DATABUILDERAXLibLB.DBPlcDevice.DKVNano_MR, upperWord, upper);
                }
            }
            catch (Exception ex)
            {
                // Notify the user if there's an error writing to the PLC.
                MessageBox.Show($"Error writing to PLC: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUp_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitYCw);
        }

        #endregion

        private void BtnUp_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitYCw);
        }

        private void BtnUpRight_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitYCw);
            OnBitMR(BitXCw);
        }

        private void BtnUpRight_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitYCw);
            OffBitMR(BitXCw);
        }

        private void BtnRight_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitXCw);
        }

        private void BtnRight_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitXCw);
        }

        private void BtnLeft_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitXCcw);
        }

        private void BtnLeft_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitXCcw);
        }


        private void BtnRightDown_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitYCcw);
            OnBitMR(BitXCw);

        }

        private void BtnRightDown_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitYCcw);
            OffBitMR(BitXCw);
        }

        private void BtnDown_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitYCcw);
        }

        private void BtnDown_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitYCcw);
        }

        private void BtnDownLeft_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitYCcw);
            OnBitMR(BitXCcw);
        }

        private void BtnDownLeft_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitYCcw);
            OffBitMR(BitXCcw);
        }

        private void BtnLeftUp_MouseDown(object sender, MouseEventArgs e)
        {
            OnBitMR(BitYCw);
            OnBitMR(BitXCcw);
        }

        private void BtnLeftUp_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitYCw);
            OffBitMR(BitXCcw);
        }

        private void BtnOrigin_MouseDown(object sender, MouseEventArgs e)
        {
            if (isOrigin)
                OnBitMR(BitStop);
            else
                OnBitMR(BitOrigin);
        }

        private void BtnOrigin_MouseUp(object sender, MouseEventArgs e)
        {
            OffBitMR(BitOrigin);
            OffBitMR(BitStop);
        }
        private MapPage _mapPage;
        private void LbShowMap_Click(object sender, EventArgs e)
        {
            if (_mapPage == null || _mapPage.IsDisposed)
            {
                _mapPage = new MapPage();
                _mapPage.FormClosed += (s, args) => _mapPage = null;
                _mapPage.Show();
                _mapPage.baseWidth = (int)(maxWorkingDisX * 2);
                _mapPage.baseHeight = (int)(maxWorkingDisY * 2);
                _mapPage.AutoChangeMapSize();
            }
            else
            {
                _mapPage.Focus();
            }
        }


        public static float Map(float x, float inMin, float inMax, float outMin, float outMax)
        {
            return (x - inMin) * (outMax - outMin) / (inMax - inMin) + outMin;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveControlConfigToFile();

            SetUpPLCSignals();

        }


    }
}
