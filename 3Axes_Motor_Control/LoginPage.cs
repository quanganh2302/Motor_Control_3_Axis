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
    public partial class LoginPage : Form
    {
        string _userName = "admin";
        string _password = "dsm2021@";

        //private SettingForm settingForm;
        private string PasswordRecover = Properties.Settings.Default.secondePassword;
        private string DecodePassword(string encodedPassword)
        {
            string[] codes = encodedPassword.Split('-');
            char[] chars = new char[codes.Length];
            for (int i = 0; i < codes.Length; i++)
            {
                chars[i] = (char)int.Parse(codes[i]);
            }
            return new string(chars);
        }
        public LoginPage()
        {
            InitializeComponent();
            this.BackColor = CardBg;
            this.Location = new Point(100, 400);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            LoginFunc();

        }

        private void LoginFunc()
        {
            string userInput = TbUserName.Text;
            string passwordInput = TbPass.Text;

            if (userInput == _userName && (passwordInput == _password || passwordInput == DecodePassword(PasswordRecover)))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TbPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
                LoginFunc();
        }
    }
}
