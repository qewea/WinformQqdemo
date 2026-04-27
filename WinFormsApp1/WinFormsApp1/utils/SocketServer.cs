using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace qqDest.utils
{
    public class SocketServer
    {
        private TcpListener? listener;
        private Thread? listenThread;
        private bool isRunning;
        private readonly List<ClientInfo> clients = new List<ClientInfo>();
        private readonly object clientLock = new object();

        public event Action<string>? ClientConnected;
        public event Action<string>? ClientDisconnected;
        public event Action<string, string>? MessageReceived;

        public void Start(int port)
        {
            try
            {
                Console.WriteLine($"=== 开始启动服务器 ===");
                Console.WriteLine($"准备启动服务器，监听端口: {port}");
                // 确保之前的服务器已停止
                if (listener != null)
                {
                    Console.WriteLine("之前的TcpListener存在，正在停止...");
                    listener.Stop();
                    listener = null;
                    Console.WriteLine("之前的TcpListener已停止");
                }
                
                // 尝试创建并启动TcpListener
                try
                {
                    listener = new TcpListener(IPAddress.Any, port);
                    Console.WriteLine("TcpListener创建成功");
                    
                    Console.WriteLine("正在启动TcpListener...");
                    listener.Start();
                    Console.WriteLine("TcpListener启动成功");
                    Console.WriteLine($"服务器已开始监听端口: {port}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"创建或启动TcpListener失败: {ex.Message}");
                    // 尝试使用备用端口
                    port = 8889;
                    Console.WriteLine($"尝试使用备用端口: {port}");
                    listener = new TcpListener(IPAddress.Any, port);
                    listener.Start();
                    Console.WriteLine($"TcpListener在备用端口 {port} 启动成功");
                    Console.WriteLine($"服务器已开始监听备用端口: {port}");
                }
                
                isRunning = true;
                Console.WriteLine("服务器状态设置为运行中");
                
                // 确保之前的线程已停止
                if (listenThread != null && listenThread.IsAlive)
                {
                    Console.WriteLine("等待之前的监听线程停止...");
                    listenThread.Join(1000);
                    Console.WriteLine("之前的监听线程已停止");
                }
                
                listenThread = new Thread(ListenForClients);
                listenThread.IsBackground = true;
                listenThread.Start();
                Console.WriteLine($"服务器监听线程已启动");
                Console.WriteLine($"=== 服务器启动完成 ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== 启动服务器失败 ===");
                Console.WriteLine($"启动服务器失败: {ex.Message}");
                // 确保状态被正确设置
                isRunning = false;
                if (listener != null)
                {
                    try
                    {
                        listener.Stop();
                    }
                    catch { }
                    listener = null;
                }
                Console.WriteLine($"=== 服务器启动失败处理完成 ===");
            }
        }

        public void Stop()
        {
            isRunning = false;
            
            lock (clientLock)
            {
                foreach (var client in clients)
                {
                    client.Stream?.Close();
                    client.TcpClient?.Close();
                }
                clients.Clear();
            }
            
            if (listener != null)
            {
                listener.Stop();
            }
            
            if (listenThread != null && listenThread.IsAlive)
            {
                listenThread.Join(1000);
            }
        }

        private void ListenForClients()
        {
            Console.WriteLine("=== 开始监听客户端连接 ===");
            while (isRunning && listener != null)
            {
                try
                {
                    Console.WriteLine("等待客户端连接...");
                    // 使用同步接受连接，更可靠
                    TcpClient tcpClient = listener.AcceptTcpClient();
                    Console.WriteLine($"接收到客户端连接: {tcpClient.Client.RemoteEndPoint}");
                    Thread clientThread = new Thread(HandleClient);
                    clientThread.IsBackground = true;
                    clientThread.Start(tcpClient);
                }
                catch (Exception ex)
                {
                    if (isRunning)
                    {
                        Console.WriteLine($"接受客户端连接失败: {ex.Message}");
                        // 不要在异常时直接break，继续监听
                        // 短暂暂停后继续
                        Thread.Sleep(1000);
                    }
                }
            }
            Console.WriteLine("=== 停止监听客户端连接 ===");
        }

        private void HandleClient(object? clientObj)
        {
            if (clientObj == null)
            {
                Console.WriteLine("=== 客户端对象为空 ===");
                return;
            }
            
            TcpClient tcpClient = (TcpClient)clientObj;
            NetworkStream? stream = null;
            string? clientEndPoint = null;
            ClientInfo? clientInfo = null;
            
            try
            {
                Console.WriteLine("=== 开始处理客户端连接 ===");
                stream = tcpClient.GetStream();
                if (stream == null)
                {
                    Console.WriteLine("无法获取网络流");
                    tcpClient.Close();
                    return;
                }
                
                var remoteEndPoint = tcpClient.Client.RemoteEndPoint;
                if (remoteEndPoint == null)
                {
                    Console.WriteLine("客户端端点为空");
                    tcpClient.Close();
                    return;
                }
                clientEndPoint = remoteEndPoint.ToString();
                
                Console.WriteLine($"获取客户端端点: {clientEndPoint}");

                lock (clientLock)
                {
                    clientInfo = new ClientInfo
                    {
                        TcpClient = tcpClient,
                        Stream = stream,
                        EndPoint = clientEndPoint
                    };
                    clients.Add(clientInfo);
                    Console.WriteLine($"客户端已添加到列表，当前客户端数: {clients.Count}");
                }
                
                Console.WriteLine($"客户端连接: {clientEndPoint}");
                ClientConnected?.Invoke(clientEndPoint);
                
                // 广播用户加入消息
                BroadcastMessage($"用户 {clientEndPoint} 加入了聊天");
                
                // 向新客户端发送当前在线用户列表
                SendUserList(clientInfo);
                
                // 延迟一段时间，让客户端有足够的时间准备好接收消息
                Thread.Sleep(500);
                
                byte[] buffer = new byte[1024];
                int bytesRead;

                while (isRunning && tcpClient.Connected)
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
                                Console.WriteLine($"收到消息: {message} 来自 {clientEndPoint}");
                                try
                                {
                                    MessageReceived?.Invoke(clientEndPoint, message);
                                    BroadcastMessage($"[{clientEndPoint}]: {message}", clientEndPoint);
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"处理消息失败: {ex.Message}");
                                    // 继续运行，不中断连接
                                }
                            }
                            else
                            {
                                Console.WriteLine($"客户端 {clientEndPoint} 断开连接");
                                break;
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
                        Console.WriteLine($"处理客户端消息失败: {ex.Message}");
                        // 检查是否是连接关闭的异常
                        if (ex is SocketException || ex is IOException)
                        {
                            // 检查异常消息是否包含超时信息
                            if (ex.Message.Contains("超时") || ex.Message.Contains("timeout"))
                            {
                                Console.WriteLine($"客户端 {clientEndPoint} 读取超时，继续尝试");
                                // 继续运行，不中断连接
                                Thread.Sleep(1000);
                                continue;
                            }
                            Console.WriteLine($"客户端 {clientEndPoint} 连接异常");
                            break;
                        }
                        // 不要立即断开，尝试继续运行
                        Thread.Sleep(1000);
                    }
                }

                lock (clientLock)
                {
                    if (clientInfo != null && clients.Contains(clientInfo))
                    {
                        clients.Remove(clientInfo);
                        Console.WriteLine($"客户端已从列表移除，当前客户端数: {clients.Count}");
                    }
                }
                
                Console.WriteLine($"客户端断开: {clientEndPoint}");
                ClientDisconnected?.Invoke(clientEndPoint);
                
                // 广播用户离开消息
                BroadcastMessage($"用户 {clientEndPoint} 离开了聊天");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"处理客户端失败: {ex.Message}");
                if (!string.IsNullOrEmpty(clientEndPoint))
                {
                    BroadcastMessage($"用户 {clientEndPoint} 离开了聊天");
                }
                // 从客户端列表中移除
                if (clientInfo != null)
                {
                    lock (clientLock)
                    {
                        if (clients.Contains(clientInfo))
                        {
                            clients.Remove(clientInfo);
                            Console.WriteLine($"异常后客户端已从列表移除，当前客户端数: {clients.Count}");
                        }
                    }
                }
            }
            finally
            {
                try
                {
                    if (stream != null)
                    {
                        stream.Close();
                    }
                    if (tcpClient != null)
                    {
                        tcpClient.Close();
                    }
                    Console.WriteLine("客户端资源已释放");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"释放客户端资源失败: {ex.Message}");
                }
                Console.WriteLine("=== 客户端处理完成 ===");
            }
        }

        private void BroadcastMessage(string message, string? excludeClient = null)
        {
            // 添加换行符作为消息边界
            string messageWithEnding = message + "\n";
            byte[] data = Encoding.UTF8.GetBytes(messageWithEnding);
            
            lock (clientLock)
            {
                Console.WriteLine($"广播消息: {message}，排除客户端: {excludeClient}");
                Console.WriteLine($"当前客户端数量: {clients.Count}");
                
                // 遍历所有客户端，确保消息发送到每一个客户端（除了排除的客户端）
                foreach (var client in clients)
                {
                    // 检查客户端是否有效且未被排除
                    if (client != null && client.EndPoint != excludeClient && client.TcpClient != null && client.TcpClient.Connected && client.Stream != null)
                    {
                        try
                        {
                            // 发送消息
                            client.Stream.Write(data, 0, data.Length);
                            Console.WriteLine($"消息已发送到客户端: {client.EndPoint}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"向客户端 {client.EndPoint} 广播消息失败: {ex.Message}");
                            // 不要立即移除客户端，只记录错误
                        }
                    }
                }
            }
        }

        private void SendUserList(ClientInfo clientInfo)
        {
            if (clientInfo == null || clientInfo.TcpClient?.Connected != true || clientInfo.Stream == null)
            {
                return;
            }
            
            lock (clientLock)
            {
                // 先获取当前客户端列表的快照，避免在遍历过程中列表发生变化
                var currentClients = new List<ClientInfo>(clients);
                
                Console.WriteLine($"向新客户端 {clientInfo.EndPoint} 发送用户列表");
                // 向新客户端发送所有现有客户端的地址（除了自己）
                foreach (var client in currentClients)
                {
                    if (client.EndPoint != clientInfo.EndPoint)
                    {
                        try
                        {
                            string userListMessage = $"USERLIST:{client.EndPoint}\n";
                            byte[] data = Encoding.UTF8.GetBytes(userListMessage);
                            clientInfo.Stream.Write(data, 0, data.Length);
                            Console.WriteLine($"向新客户端 {clientInfo.EndPoint} 发送用户 {client.EndPoint}");
                            // 添加短暂延迟，确保消息被正确接收
                            Thread.Sleep(100);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"发送用户列表失败: {ex.Message}");
                        }
                    }
                }
                
                // 向所有其他客户端发送新用户的信息
                Console.WriteLine($"向所有其他客户端发送新用户 {clientInfo.EndPoint} 的信息");
                foreach (var client in currentClients)
                {
                    if (client.EndPoint != clientInfo.EndPoint && client.TcpClient?.Connected == true && client.Stream != null)
                    {
                        try
                        {
                            string newUserMessage = $"USERLIST:{clientInfo.EndPoint}\n";
                            byte[] data = Encoding.UTF8.GetBytes(newUserMessage);
                            client.Stream.Write(data, 0, data.Length);
                            Console.WriteLine($"向客户端 {client.EndPoint} 发送新用户 {clientInfo.EndPoint}");
                            // 添加短暂延迟，确保消息被正确接收
                            Thread.Sleep(100);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"向其他客户端发送新用户信息失败: {ex.Message}");
                        }
                    }
                }
            }
        }

        private class ClientInfo
        {
            public TcpClient? TcpClient { get; set; }
            public NetworkStream? Stream { get; set; }
            public string? EndPoint { get; set; }
        }
    }
}
