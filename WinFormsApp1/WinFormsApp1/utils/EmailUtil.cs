using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qqDest.utils
{
    public class EmailUtil
    {
        // 存储验证码和过期时间的字典
        private static System.Collections.Generic.Dictionary<string, (string code, DateTime expirationTime)> verificationCodes = new System.Collections.Generic.Dictionary<string, (string, DateTime)>();

        // 生成随机验证码
        public static string GenerateVerificationCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        // 发送验证码到邮箱
        public static async Task<bool> SendVerificationCodeAsync(string email)
        {
            try
            {
                // 生成验证码
                string code = GenerateVerificationCode();
                
                // 存储验证码，有效期5分钟
                verificationCodes[email] = (code, DateTime.Now.AddMinutes(5));

                // 开发环境：直接显示验证码，方便测试
                // 实际生产环境中，这里应该使用真实的邮件发送服务
                MessageBox.Show($"验证码已发送到 {email}\n\n您的验证码是：{code}\n\n有效期5分钟", "验证码提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // 模拟发送成功
                await Task.CompletedTask;
                return true;
            }
            catch (Exception ex)
            {
                // 记录错误日志
                Console.WriteLine($"发送验证码失败: {ex.Message}");
                return false;
            }
        }

        // 验证验证码是否正确
        public static bool VerifyVerificationCode(string email, string code)
        {
            if (verificationCodes.TryGetValue(email, out var value))
            {
                // 检查验证码是否过期
                if (DateTime.Now > value.expirationTime)
                {
                    verificationCodes.Remove(email);
                    return false;
                }

                // 检查验证码是否正确
                if (value.code == code)
                {
                    // 验证成功后移除验证码
                    verificationCodes.Remove(email);
                    return true;
                }
            }
            return false;
        }

        // 清理过期的验证码
        public static void CleanExpiredCodes()
        {
            var expiredKeys = new System.Collections.Generic.List<string>();
            foreach (var item in verificationCodes)
            {
                if (DateTime.Now > item.Value.expirationTime)
                {
                    expiredKeys.Add(item.Key);
                }
            }
            
            foreach (var key in expiredKeys)
            {
                verificationCodes.Remove(key);
            }
        }
    }
}