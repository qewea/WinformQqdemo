using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace qqDest.utils
{
  public static class PhoneUtil
    {
        /// <summary>
        /// 校验手机号格式是否合法
        /// 规则：以1开头，第二位为3-9，后面跟9位数字（共11位）
        /// </summary>
        /// <param name="userphone">要校验的手机号字符串</param>
        /// <returns>合法返回true，不合法返回false</returns>
        public static bool IsPhone(string userphone)
        {
            // 空值前置判断：避免传入null/空字符串时触发异常
            if (string.IsNullOrEmpty(userphone))
            {
                return false;
            }

            // 手机号正则表达式：1开头 + 3-9 + 9位数字
            string pattern = @"^1[3-9]\d{9}$";

            // 修复：纠正Regex.IsMatch的参数顺序
            return Regex.IsMatch(userphone, pattern);
    
        }
    }
}
