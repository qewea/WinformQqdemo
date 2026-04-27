using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp4   // 请确保命名空间与你的项目一致
{
    public class Form1 : Form   // 不再需要 partial
    {
        // 控件声明
        private Label lblQQ;
        private Label lblPwd;
        private TextBox txtQQ;
        private TextBox txtPwd;
        private CheckBox chkRemember;
        private CheckBox chkAutoLogin;
        private Button btnLogin;
        private LinkLabel linkForgot;
        private LinkLabel linkRegister;
        private PictureBox picQQ;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // 实例化控件
            this.lblQQ = new Label();
            this.lblPwd = new Label();
            this.txtQQ = new TextBox();
            this.txtPwd = new TextBox();
            this.chkRemember = new CheckBox();
            this.chkAutoLogin = new CheckBox();
            this.btnLogin = new Button();
            this.linkForgot = new LinkLabel();
            this.linkRegister = new LinkLabel();
            this.picQQ = new PictureBox();

            // 设置窗体属性
            this.Text = "QQ登录";
            this.Size = new Size(350, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(54, 156, 242);

            // picQQ（如果需要图标，请确保图片存在，否则可删除此控件）
            this.picQQ.BackColor = Color.Transparent;
            try
            {
                this.picQQ.Image = Image.FromFile("qq_logo.png");
            }
            catch { /* 忽略图片加载失败 */ }
            this.picQQ.Location = new Point(120, 20);
            this.picQQ.Size = new Size(100, 100);
            this.picQQ.SizeMode = PictureBoxSizeMode.StretchImage;

            // lblQQ
            this.lblQQ.AutoSize = true;
            this.lblQQ.BackColor = Color.Transparent;
            this.lblQQ.ForeColor = Color.White;
            this.lblQQ.Location = new Point(50, 130);
            this.lblQQ.Text = "QQ账号：";

            // txtQQ
            this.txtQQ.Location = new Point(120, 127);
            this.txtQQ.Size = new Size(150, 23);

            // lblPwd
            this.lblPwd.AutoSize = true;
            this.lblPwd.BackColor = Color.Transparent;
            this.lblPwd.ForeColor = Color.White;
            this.lblPwd.Location = new Point(50, 160);
            this.lblPwd.Text = "密码：";

            // txtPwd
            this.txtPwd.Location = new Point(120, 157);
            this.txtPwd.Size = new Size(150, 23);
            this.txtPwd.PasswordChar = '*';

            // chkRemember
            this.chkRemember.AutoSize = true;
            this.chkRemember.BackColor = Color.Transparent;
            this.chkRemember.ForeColor = Color.White;
            this.chkRemember.Location = new Point(50, 190);
            this.chkRemember.Text = "记住密码";

            // chkAutoLogin
            this.chkAutoLogin.AutoSize = true;
            this.chkAutoLogin.BackColor = Color.Transparent;
            this.chkAutoLogin.ForeColor = Color.White;
            this.chkAutoLogin.Location = new Point(150, 190);
            this.chkAutoLogin.Text = "自动登录";

            // btnLogin
            this.btnLogin.BackColor = Color.FromArgb(0, 122, 204);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(100, 220);
            this.btnLogin.Size = new Size(120, 30);
            this.btnLogin.Text = "登录";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);

            // linkForgot
            this.linkForgot.AutoSize = true;
            this.linkForgot.BackColor = Color.Transparent;
            this.linkForgot.LinkColor = Color.White;
            this.linkForgot.Location = new Point(50, 260);
            this.linkForgot.Text = "忘记密码？";

            // linkRegister
            this.linkRegister.AutoSize = true;
            this.linkRegister.BackColor = Color.Transparent;
            this.linkRegister.LinkColor = Color.White;
            this.linkRegister.Location = new Point(250, 260);
            this.linkRegister.Text = "注册账号";

            // 将控件添加到窗体
            this.Controls.Add(this.picQQ);
            this.Controls.Add(this.lblQQ);
            this.Controls.Add(this.txtQQ);
            this.Controls.Add(this.lblPwd);
            this.Controls.Add(this.txtPwd);
            this.Controls.Add(this.chkRemember);
            this.Controls.Add(this.chkAutoLogin);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.linkForgot);
            this.Controls.Add(this.linkRegister);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string qq = txtQQ.Text.Trim();
            string pwd = txtPwd.Text;

            if (qq == "10000" && pwd == "123456")
            {
                MessageBox.Show("登录成功！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("QQ号或密码错误！", "登录失败",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
