
namespace _3Axes_Motor_Control
{
    partial class LoginPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginPage));
            this.BtnLogin = new _3Axes_Motor_Control.DSM_CustomUI.DSM_Button();
            this.label1 = new System.Windows.Forms.Label();
            this.TbUserName = new _3Axes_Motor_Control.DSM_CustomUI.DSM_TextBox();
            this.TbPass = new _3Axes_Motor_Control.DSM_CustomUI.DSM_TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // BtnLogin
            // 
            this.BtnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(62)))), ((int)(((byte)(58)))));
            this.BtnLogin.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(62)))), ((int)(((byte)(58)))));
            this.BtnLogin.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnLogin.BorderRadius = 8;
            this.BtnLogin.BorderSize = 1;
            this.BtnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnLogin.FlatAppearance.BorderSize = 0;
            this.BtnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnLogin.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Bold);
            this.BtnLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnLogin.Location = new System.Drawing.Point(261, 134);
            this.BtnLogin.Name = "BtnLogin";
            this.BtnLogin.Size = new System.Drawing.Size(93, 36);
            this.BtnLogin.TabIndex = 0;
            this.BtnLogin.Text = "Login";
            this.BtnLogin.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.BtnLogin.TextContent = "Login";
            this.BtnLogin.UseVisualStyleBackColor = false;
            this.BtnLogin.Click += new System.EventHandler(this.BtnLogin_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(55, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 19);
            this.label1.TabIndex = 1;
            this.label1.Text = "User name:";
            // 
            // TbUserName
            // 
            this.TbUserName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.TbUserName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TbUserName.BorderForcusColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(89)))), ((int)(((byte)(42)))));
            this.TbUserName.BorderSize = 1;
            this.TbUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TbUserName.Location = new System.Drawing.Point(154, 43);
            this.TbUserName.Margin = new System.Windows.Forms.Padding(0);
            this.TbUserName.Multiline = false;
            this.TbUserName.Name = "TbUserName";
            this.TbUserName.Padding = new System.Windows.Forms.Padding(4);
            this.TbUserName.PasswordChar = false;
            this.TbUserName.Size = new System.Drawing.Size(200, 26);
            this.TbUserName.TabIndex = 2;
            this.TbUserName.UnderlineStyle = true;
            // 
            // TbPass
            // 
            this.TbPass.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.TbPass.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TbPass.BorderForcusColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(89)))), ((int)(((byte)(42)))));
            this.TbPass.BorderSize = 1;
            this.TbPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.TbPass.Location = new System.Drawing.Point(154, 85);
            this.TbPass.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.TbPass.Multiline = false;
            this.TbPass.Name = "TbPass";
            this.TbPass.Padding = new System.Windows.Forms.Padding(4);
            this.TbPass.PasswordChar = true;
            this.TbPass.Size = new System.Drawing.Size(200, 26);
            this.TbPass.TabIndex = 4;
            this.TbPass.UnderlineStyle = true;
            this.TbPass.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TbPass_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(55, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "Password:";
            // 
            // LoginPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 189);
            this.Controls.Add(this.TbPass);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TbUserName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnLogin);
            this.Font = new System.Drawing.Font("Century Gothic", 8.25F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "LoginPage";
            this.Text = "Login Page";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DSM_CustomUI.DSM_Button BtnLogin;
        private System.Windows.Forms.Label label1;
        private DSM_CustomUI.DSM_TextBox TbUserName;
        private DSM_CustomUI.DSM_TextBox TbPass;
        private System.Windows.Forms.Label label2;
    }
}