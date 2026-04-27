using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class TestClient
{
    static void Main()
    {
        try
        {
            Console.WriteLine("测试客户端启动...");
            TcpClient client = new TcpClient();
            client.Connect("127.0.0.1", 8888);
            Console.WriteLine("成功连接到服务器！");
            
            NetworkStream stream = client.GetStream();
            
            // 发送测试消息
            string message = "Hello from test client!";
            byte[] data = Encoding.UTF8.GetBytes(message);
            stream.Write(data, 0, data.Length);
            Console.WriteLine("已发送消息: " + message);
            
            // 接收服务器响应
            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("收到服务器响应: " + response);
            
            // 保持连接
            Console.WriteLine("按任意键退出...");
            Console.ReadKey();
            
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("连接失败: " + ex.Message);
        }
    }
}