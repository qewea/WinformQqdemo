using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace qqDest.utils
{
    public class SocketClient
    {
        private TcpClient? client;
        private NetworkStream? stream;
        private Thread? receiveThread;
        private bool isRunning;

        public event Action<string>? MessageReceived;
        public event Action<bool>? ConnectionStatusChanged;

        public bool IsConnected => client?.Connected ?? false;
        public string? LocalEndPoint => client?.Client?.LocalEndPoint?.ToString();

        public void Connect(string serverIP, int serverPort)
        {
            try
            {
                // 确保之前的连接已断开
                if (client != null && client.Connected)
                {
                    Console.WriteLine("之前的连接已存在，正在断开...");
                    Disconnect();
                }
                
                Console.WriteLine($"尝试连接服务器: {serverIP}:{serverPort}");
                client = new TcpClient();
                // 设置发送超时时间为5秒
                client.SendTimeout = 5000;
                // 禁用Nagle算法，提高实时性
                client.NoDelay = true;
                
                // 使用同步连接方式，更可靠
                Console.WriteLine("正在连接...");
                client.Connect(serverIP, serverPort);
                Console.WriteLine($"成功连接到服务器: {serverIP}:{serverPort}");
                
                stream = client.GetStream();
                if (stream == null)
                {
                    throw new Exception("无法获取网络流");
                }
                Console.WriteLine("成功获取网络流");
                
                isRunning = true;
                
                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();
                
                ConnectionStatusChanged?.Invoke(true);
                Console.WriteLine("连接成功，开始接收消息");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"连接服务器失败: {ex.Message}");
                // 确保客户端被正确清理
                if (client != null)
                {
                    try
                    {
                        client.Close();
                    }
                    catch { }
                    client = null;
                }
                stream = null;
                isRunning = false;
                ConnectionStatusChanged?.Invoke(false);
            }
        }

        public void Disconnect()
        {
            isRunning = false;
            
            if (stream != null)
            {
                stream.Close();
            }
            
            if (client != null)
            {
                client.Close();
            }
            
            if (receiveThread != null && receiveThread.IsAlive)
            {
                receiveThread.Join(1000);
            }
            
            ConnectionStatusChanged?.Invoke(false);
        }

        public void SendMessage(string message)
        {
            if (IsConnected && stream != null)
            {
                try
                {
                    // 添加换行符作为消息边界
                    string messageWithEnding = message + "\n";
                    byte[] data = Encoding.UTF8.GetBytes(messageWithEnding);
                    stream.Write(data, 0, data.Length);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"发送消息失败: {ex.Message}");
                    // 不要立即断开连接，尝试继续运行
                    // Disconnect();
                }
            }
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];
            int bytesRead;

            Console.WriteLine("=== 开始接收消息 ===");
            while (isRunning && client != null && client.Connected && stream != null)
            {
                try
                {
                    // 检查流是否可读
                    if (stream.DataAvailable)
                    {
                        bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            Console.WriteLine($"收到消息: {message}");
                            // 处理可能的多条消息
                            string[] messages = message.Split(new[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);
                            foreach (string msg in messages)
                            {
                                try
                                {
                                    MessageReceived?.Invoke(msg);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"处理消息失败: {ex.Message}");
                                    // 继续处理下一条消息，不中断连接
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("读取到0字节，客户端可能已断开");
                            // 不要立即断开，尝试继续运行
                            Thread.Sleep(1000);
                            continue;
                        }
                    }
                    else
                    {
                        // 短暂暂停，避免CPU占用过高
                        Thread.Sleep(100);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"接收消息失败: {ex.Message}");
                    // 不要立即断开，尝试继续运行
                    Thread.Sleep(1000);
                    // 检查客户端是否仍然连接
                    if (client != null && !client.Connected)
                    {
                        Console.WriteLine("客户端已断开连接");
                        break;
                    }
                }
            }

            Console.WriteLine("=== 停止接收消息 ===");
            Disconnect();
        }
    }
}
