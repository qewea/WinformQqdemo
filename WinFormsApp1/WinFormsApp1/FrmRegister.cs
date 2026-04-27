using qqDest.Enitity;
using qqDest.Service;
using qqDest.ServiceImple;
using qqDest.utils; // 必须引用Log类
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

// 修复：命名空间统一为qqDest，与Log.cs一致
namespace qqDest
{
    public partial class FrmRegister : Form
    {
        public FrmRegister()
        {
            InitializeComponent();
        }

        public IUserService userService { get; set; }

        private void FrmRegister_Load(object sender, EventArgs e)
        {
            userService = new UserServiceImple();
            this.button1.Enabled = false;
            this.button3.Click += button3_Click;
            this.txtEmail.TextChanged += txtEmail_TextChanged;
            this.textBox4.TextChanged += textBox4_TextChanged;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 发送验证码按钮
        private async void button3_Click(object sender, EventArgs e)
        {
            string email = textBox4.Text.Trim();
            if (!IsValidEmail(email))
            {
                MessageBox.Show("请输入有效的邮箱地址");
                return;
            }

            // 禁用发送按钮，防止重复点击
            button3.Enabled = false;
            button3.Text = "发送中...";

            try
            {
                bool result = await EmailUtil.SendVerificationCodeAsync(email);
                if (result)
                {
                    MessageBox.Show("验证码已发送到您的邮箱，请查收");
                    // 开始倒计时
                    StartCountdown();
                }
                else
                {
                    MessageBox.Show("发送验证码失败，请稍后重试");
                    button3.Enabled = true;
                    button3.Text = "发送邮箱验证码";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送验证码时出错：{ex.Message}");
                button3.Enabled = true;
                button3.Text = "发送邮箱验证码";
            }
        }

        // 倒计时功能
        private async void StartCountdown()
        {
            int countdown = 60;
            while (countdown > 0)
            {
                button3.Text = $"{countdown}秒后重发";
                await System.Threading.Tasks.Task.Delay(1000);
                countdown--;
            }
            button3.Enabled = true;
            button3.Text = "发送邮箱验证码";
        }

        // 注册按钮：async void 支持异步调用
        private async void button1_Click(object sender, EventArgs e)
        {
            string email = textBox4.Text.Trim();
            string code = txtEmail.Text.Trim();

            // 验证邮箱验证码
            if (!EmailUtil.VerifyVerificationCode(email, code))
            {
                MessageBox.Show("验证码错误或已过期");
                return;
            }

            User user = new User();
            // 修复：注册时给UserName赋值（否则日志中UserName为null）
            user.UserName = textBox1.Text.Trim(); // 账号=用户名输入框
            user.NickName = textBox1.Text.Trim(); // 昵称也用用户名（可根据实际调整）
            user.PassWord = textBox2.Text.Trim();
            user.Phone = textBox3.Text.Trim();
            user.Email = textBox4.Text.Trim();

            bool registerResult = userService.Register(user);
            if (registerResult)
            {
                // 强制调用日志，带弹窗提示
                await Log.WriteRegisterLogAsync(user, true);

                MessageBox.Show("注册成功");
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                await Log.WriteRegisterLogAsync(user, false);
                MessageBox.Show("注册失败 , 手机号已经存在");
                this.textBox3.Clear();
            }
        }

        private void WatchText()
        {
            string str1 = textBox1.Text.Trim();
            string str2 = textBox2.Text.Trim();
            string str3 = textBox3.Text.Trim();
            string email = textBox4.Text.Trim();
            string code = txtEmail.Text.Trim();

            this.button1.Enabled = false;
            if (userService.CheckUserInput(str1, str2) && PhoneUtil.IsPhone(str3) && IsValidEmail(email) && !string.IsNullOrEmpty(code))
            {
                this.button1.Enabled = true;
            }
        }

        // 邮箱格式验证
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void textBox1_TextChanged(object sender, EventArgs e) => WatchText();
        private void textBox2_TextChanged(object sender, EventArgs e) => WatchText();
        private void textBox3_TextChanged(object sender, EventArgs e) => WatchText();
        private void textBox4_TextChanged(object sender, EventArgs e) => WatchText();
        private void txtEmail_TextChanged(object sender, EventArgs e) => WatchText();
    }
}