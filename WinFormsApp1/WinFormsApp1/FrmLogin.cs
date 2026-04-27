using qqDest;
using qqDest.Enitity;
using qqDest.Service;
using qqDest.ServiceImple;
using System.Windows.Forms.Design;



namespace WinFormsApp1
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        /// <summary>
        /// ȫ�����Դ����߼�
        /// </summary>
        //��¼ҵ���߼�
        public IUserService userService { get; set; }


        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.btnLogin.Enabled = false;
            textUser.Clear();
            textPwb.Clear();

            userService = new UserServiceImple();//��ʵ����ע���ȫ������



        }

        private void textUser_TextChanged(object sender, EventArgs e)
        {
            string usen = textUser.Text.Trim();
            string pwd = textPwb.Text.Trim();

            this.btnLogin.Enabled = false;
            if (userService.CheckUserInput(usen, pwd))
            {
                this.btnLogin.Enabled = true;
            }


        }

        private void textPwb_TextChanged(object sender, EventArgs e)
        {
            string usen = textUser.Text.Trim();
            string pwd = textPwb.Text.Trim();

            //�ж������Ƿ�Ϊ�� 
            this.btnLogin.Enabled = false;
            if (userService.CheckUserInput(usen, pwd))
            {
                this.btnLogin.Enabled = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //���룺
            //1.��ȡ�˺�����
            User user = new User();
            //��װ�˺�����
            user.UserName = textUser.Text.Trim();
            user.PassWord = textPwb.Text.Trim();

            if (userService.Login(user))
            {
                // 获取用户完整信息
                User loggedInUser = userService.GetUserByUserName(user.UserName);
                if (loggedInUser != null)
                {
                    // 保存登录用户信息
                    Program.LoggedInUser = loggedInUser;
                }
                MessageBox.Show("登录成功");
                //TODO չʾ����һ������
                this.DialogResult = DialogResult.OK;

            }
            else
            {
                MessageBox.Show("登陆失败");
                //��������
                this.textPwb.Clear();
            }
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            FrmRegister frmRegister = new FrmRegister();
            this.Hide();
            frmRegister.FormClosed += FrmRegister_FormClosed;//������رյ�ʱ�򴥷�

            if (frmRegister.ShowDialog() == DialogResult.OK)//  //ģ̬����
            {
                this.Show();
            }
        }

        private void FrmRegister_FormClosed(object? sender, FormClosedEventArgs e)
        {
            this.Show();
        }

      
    }
}

