using qqDest.Enitity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qqDest.utils
{
    public static class UserUtils
    {
        /// <summary>
        /// 生成用户名随机数字
        /// </summary>
        /// <param name="length">用户账号</param>
        /// <returns></returns>
        public static string CreateCount(int length)
        {
        newUserCount:
            Random r = new Random();
            StringBuilder sb = new StringBuilder();
            string userCount = "";
            for (int i = 0; i < length; i++)
            {
                sb.Append(r.Next(9));
            }
            userCount= sb.ToString();
            if (CheckUserCount(userCount))
            {
                return userCount;
            }
            else
            {
                goto newUserCount;
            }
        }

        /// <summary>
        /// 检查用户邮箱是否已经存在
        /// </summary>
        /// <param name="userCount"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private static bool CheckUserCount(string userCount)
        {
            UserDB dB = new UserDB();
            foreach (var item in dB.users)
            {
                if (item.UserName==userCount)
                {
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}
