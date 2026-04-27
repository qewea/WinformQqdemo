using qqDest.Enitity;
using qqDest.Service;
using qqDest.ServiceImple;
using System;
using System.Windows.Forms;

namespace qqDest
{
    public partial class FrmAccountModify : Form
    {
        private User user;
        private IUserService userService;

        public FrmAccountModify(User user)
        {
            InitializeComponent();
            this.user = user;
            this.userService = new UserServiceImple();
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            if (user != null)
            {
                txtUserName.Text = user.UserName;
                txtNickName.Text = user.NickName;
                txtPhone.Text = user.Phone;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 验证输入
            if (string.IsNullOrEmpty(txtNickName.Text) || string.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("昵称和手机号不能为空", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 如果修改了密码
            if (!string.IsNullOrEmpty(txtPassword.Text))
            {
                user.PassWord = txtPassword.Text;
            }

            // 更新用户信息
            user.NickName = txtNickName.Text;
            user.Phone = txtPhone.Text;

            MessageBox.Show("账号信息已更新", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}