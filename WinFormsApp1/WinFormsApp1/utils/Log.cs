using qqDest.Enitity; // 仅保留必要引用，删除冗余的using qqDest;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // 新增：用于弹窗提示日志错误

namespace qqDest.utils
{
    /// <summary>
    /// 日志工具类：负责将User数据写入Resources/日志.txt
    /// </summary>
    public static class Log
    {
        private static readonly string _logFilePath;

        static Log()
        {
            // 修复路径：强制指向项目源码的Resources（调试更直观）
            // 若要发布，可改回AppDomain.CurrentDomain.BaseDirectory
            string projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
            string resourcesDir = Path.Combine(projectDir, "Resources");

            if (!Directory.Exists(resourcesDir))
            {
                Directory.CreateDirectory(resourcesDir);
            }
            _logFilePath = Path.Combine(resourcesDir, "注册日志.txt");

            // 调试：输出路径到控制台，方便确认
            Console.WriteLine($"日志文件路径：{_logFilePath}");
        }

        public static async Task WriteRegisterLogAsync(User user, bool isSuccess)
        {
            try
            {
                StringBuilder logBuilder = new StringBuilder();
                logBuilder.AppendLine($"【{DateTime.Now:yyyy-MM-dd HH:mm:ss}】用户注册");
                logBuilder.AppendLine($"注册结果：{(isSuccess ? "成功" : "失败")}");

                if (user != null)
                {
                    // 修复：补充注册时的字段，避免null
                    var safeUser = new
                    {
                        Id = user.Id,
                        UserName = user.UserName ?? "未设置账号", // 注册时可能未赋值，给默认值
                        NickName = user.NickName ?? "未设置昵称",
                        PassWord = user.PassWord ?? "未设置密码",
                        Phone = user.Phone ?? "未设置手机号"
                    };
                    logBuilder.AppendLine("用户信息：");
                    logBuilder.AppendLine(JsonConvert.SerializeObject(safeUser, Formatting.Indented));
                }

                logBuilder.AppendLine("----------------------------------------");
                logBuilder.AppendLine();

                // 同步写入（调试阶段优先，避免异步吞异常）
                // 发布时改回 await File.AppendAllTextAsync
                File.AppendAllText(_logFilePath, logBuilder.ToString(), Encoding.UTF8);
                await Task.CompletedTask; // 保持异步签名

                // 调试：提示日志写入成功
                MessageBox.Show($"日志已写入：{_logFilePath}", "日志提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // 修复：弹窗提示日志错误，便于排查
                MessageBox.Show($"日志写入失败：{ex.Message}\n路径：{_logFilePath}", "日志错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw; // 继续抛出，让上层感知
            }
        }
    }
}