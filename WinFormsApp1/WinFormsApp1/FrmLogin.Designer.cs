namespace WinFormsApp1
{
    partial class FrmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            labUser = new Label();
            labelPwb = new Label();
            btnLogin = new Button();
            btnRegister = new Button();
            btnClose = new Button();
            textUser = new TextBox();
            textPwb = new TextBox();
            SuspendLayout();
            // 
            // labUser
            // 
            labUser.AutoSize = true;
            labUser.Font = new Font("Microsoft YaHei UI", 20F);
            labUser.Location = new Point(25, 94);
            labUser.Name = "labUser";
            labUser.Size = new Size(122, 45);
            labUser.TabIndex = 0;
            labUser.Text = "账号：";
            // 
            // labelPwb
            // 
            labelPwb.AutoSize = true;
            labelPwb.Font = new Font("Microsoft YaHei UI", 20F);
            labelPwb.Location = new Point(25, 180);
            labelPwb.Name = "labelPwb";
            labelPwb.Size = new Size(122, 45);
            labelPwb.TabIndex = 1;
            labelPwb.Text = "密码：";
            // 
            // btnLogin
            // 
            btnLogin.Enabled = false;
            btnLogin.Location = new Point(69, 298);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(288, 42);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "登录";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(69, 368);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(288, 39);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "注册";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(69, 432);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(288, 39);
            btnClose.TabIndex = 4;
            btnClose.Text = "退出";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += button3_Click;
            // 
            // textUser
            // 
            textUser.Location = new Point(140, 94);
            textUser.Multiline = true;
            textUser.Name = "textUser";
            textUser.Size = new Size(217, 45);
            textUser.TabIndex = 5;
            textUser.TextChanged += textUser_TextChanged;
            // 
            // textPwb
            // 
            textPwb.Location = new Point(140, 180);
            textPwb.Multiline = true;
            textPwb.Name = "textPwb";
            textPwb.Size = new Size(217, 45);
            textPwb.TabIndex = 6;
            textPwb.TextChanged += textPwb_TextChanged;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = qqDest.Resource1._long;
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(448, 483);
            Controls.Add(textPwb);
            Controls.Add(textUser);
            Controls.Add(btnClose);
            Controls.Add(btnRegister);
            Controls.Add(btnLogin);
            Controls.Add(labelPwb);
            Controls.Add(labUser);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmLogin";
            Text = "qq";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labUser;
        private Label labelPwb;
        private Button btnLogin;
        private Button btnRegister;
        private Button btnClose;
        private TextBox textUser;
        private TextBox textPwb;
    }
}
