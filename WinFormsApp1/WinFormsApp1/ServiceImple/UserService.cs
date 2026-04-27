using qqDest;
using qqDest.Enitity;
using qqDest.Service;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1;


namespace qqDest.ServiceImple
{
   
    public class UserServiceImple : IUserService
    {
        public const int USER_COUNT = 6;

        private static readonly UserDB userDB = new UserDB();

        public UserServiceImple( )
        {
        }

        public bool CheckUserInput(string str1, string str2)
        {
            if (   !(string.IsNullOrEmpty(str1)) && !(string.IsNullOrEmpty(str2))       )           
            {
                if ((str1.Length <= USER_COUNT) && (str2.Length <= USER_COUNT))
                {
                    return true;
                }

            }
            return false;
        }

        public bool Login(User user)
        {
            if (user ==null)
            {
                return false;
            }
            foreach (var item in userDB.users)
            {
                if (user.UserName==item.UserName && user.PassWord==item.PassWord)
                {
                    return true;
                }
            }

            return false;
        }

        public User GetUserByUserName(string userName)
        {
            return userDB.users.FirstOrDefault(u => u.UserName == userName);
        }

        public bool Register(User user)
        {
            if (string.IsNullOrEmpty(user.NickName)|| 
                string.IsNullOrEmpty(user.PassWord)|| string.IsNullOrEmpty(user.Phone))
            {
                return false;
            }

            foreach (var item in userDB.users)
            {
                if (user.Phone == item.Phone)
                {
                    return false;
                }
            }
            //TODO数据写进去
            userDB.users.Add(user);
            return true;
        }
    }
}
