using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using static _3Axes_Motor_Control.Axes_motor_control;

namespace _3Axes_Motor_Control.DSM_CustomUI
{
    public class DSM_ActiveButton : Panel
    {
        public enum ButtonState
        {
            Normal,
            Active,
            Emergency
        }

        private readonly Color normalColor = ColorTranslator.FromHtml("#696969");
        private readonly Color activeColor = ActiveColor;
        private readonly Color emergencyColor = EmergencyRed;
        private ButtonState currentState = ButtonState.Normal;

        [Category("Custom props")]
        public ButtonState State
        {
            get { return currentState; }
            set
            {
                currentState = value;
                Invalidate(); // Redraw the panel
            }
        }
        private Point position;
        [Category("Custom props")]
        public Point Position
        {
            get { return position; }
            set
            {
                position = value;
                Location = position; // Update the location of the button
            }
        }
        public DSM_ActiveButton()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Size = new Size(32, 32); // Default size
            //this.Click += ActiveButton_Click;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Determine the size of the circle
            int diameter = Math.Min(ClientSize.Width, ClientSize.Height) - 4;
            Rectangle rect = new Rectangle(2, 2, diameter, diameter);

            // Determine the color based on the state
            Color fillColor = normalColor;
            switch (State)
            {
                case ButtonState.Active:
                    fillColor = activeColor;
                    break;
                case ButtonState.Emergency:
                    fillColor = emergencyColor;
                    break;
            }

            // Draw the circle
            using (Brush brush = new SolidBrush(fillColor))
            {
                g.FillEllipse(brush, rect);
            }
        }
    }
}