using qqDest;
using qqDest.Enitity;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        /// 登录用户信息
        /// </summary>
        public static User LoggedInUser { get; set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            //ģ̬����
            FrmLogin frmLogin = new FrmLogin();
            if (frmLogin.ShowDialog() == DialogResult.OK) //��ShowDialogģ̬����Ϻ����������
            {
                //Ӧ�ó���run˭ ˭����������
                Application.Run(new FrmMain());
            }
         
        }
    }
}