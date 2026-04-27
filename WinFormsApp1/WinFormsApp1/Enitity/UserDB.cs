using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace qqDest.Enitity
{
    internal class UserDB
    {
        public List<User> users {  get; set; }
        public UserDB()
        {
            InitUser();
        }

        /// <summary>
        /// 初始化用户信息
        /// </summary>
        private void InitUser()
        { 
            users = new List<User>();
            users.Add(new User() {UserName="qq",PassWord="123",Phone ="1",NickName ="1" });
            users.Add(new User() { UserName = "ww", PassWord = "321", Phone = "2", NickName = "1" });
        }
    }
}
