using qqDest.Enitity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace qqDest.Service
{
    /// <summary>
    /// 只存放用户相关的接口定义
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// 登入接口
        /// </summary>
        /// <param name="user">账号</param>
        /// <param name="passWord">密码</param>
        /// <returns></returns>
        bool Login(User user);

        /// <summary>
        /// 检查账号密码是否有一个为空 且长度6以内
        /// </summary>
        /// <param name="str1"></param>
        /// <param name="str2"></param>
        /// <returns></returns>
        bool CheckUserInput(string str1,string str2);

        /// <summary>
        /// 注册用户
        /// </summary>
        /// <param name="user">用户信息</param>
        /// <returns></returns>
        bool Register(User user);

        /// <summary>
        /// 根据用户名获取用户信息
        /// </summary>
        /// <param name="userName">用户名</param>
        /// <returns>用户信息</returns>
        User GetUserByUserName(string userName);

    }
}
