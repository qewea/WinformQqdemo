﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using qqDest.utils;
using qqDest.Enitity;
using WinFormsApp1;

namespace qqDest
{
    public partial class FrmMain : Form
    {
        private SocketServer? server;
        private SocketClient? client;
        private List<string> connectedClients = new List<string>();
        private string? localEndPoint;
        private Dictionary<string, string> clientNickNames = new Dictionary<string, string>();

        public string? LocalEndPoint
        {
            get { return localEndPoint; }
            set { localEndPoint = value; }
        }

        public FrmMain()
        {
            InitializeComponent();
            // 自动初始化socket，登录后自动连接服务端
            AddServerMessage("正在自动连接服务器...");
            InitializeSocket();
        }

        private void InitializeSocket()
        {
            // 显示服务器设置对话框
            string serverAddress = GetServerIP();
            
            // 解析服务器地址和端口
            string serverIP;
            int serverPort = 8888;
            
            // 检查地址是否包含端口号
            if (serverAddress.Contains(":"))
            {
                string[] parts = serverAddress.Split(':');
                serverIP = parts[0];
                if (parts.Length > 1 && int.TryParse(parts[1], out int port))
                {
                    serverPort = port;
                }
            }
            else
            {
                serverIP = serverAddress;
            }
            
            // 尝试作为客户端连接
            client = new SocketClient();
            client.MessageReceived += OnClientMessageReceived;
            client.ConnectionStatusChanged += OnConnectionStatusChanged;
            
            try
            {
                AddServerMessage($"尝试连接服务器: {serverIP}:{serverPort}...");
                client.Connect(serverIP, serverPort);
                // 等待连接状态更新
                Thread.Sleep(2000);
                if (!client.IsConnected)
                {
                    throw new Exception("连接失败，尝试启动本地服务器");
                }
                // 延迟获取本地端点，确保它已经完全设置好
                Thread.Sleep(500);
                localEndPoint = client.LocalEndPoint;
                Console.WriteLine($"存储本地端点: {localEndPoint}");
            }
            catch (Exception ex)
            {
                AddServerMessage($"连接失败: {ex.Message}");
                AddServerMessage("启动服务器中...");
                server = new SocketServer();
                server.ClientConnected += OnClientConnected;
                server.ClientDisconnected += OnClientDisconnected;
                server.MessageReceived += OnServerMessageReceived;
                server.Start(8888);
                
                // 等待服务器启动完成（添加2秒延迟）
                AddServerMessage("等待服务器启动完成...");
                Thread.Sleep(2000);
                
                // 创建新的客户端实例并连接
                AddServerMessage("尝试连接本地服务器...");
                client = new SocketClient();
                client.MessageReceived += OnClientMessageReceived;
                client.ConnectionStatusChanged += OnConnectionStatusChanged;
                try
                {
                    client.Connect("127.0.0.1", 8888);
                    // 等待连接状态更新
                    Thread.Sleep(2000);
                    if (!client.IsConnected)
                    {
                        AddServerMessage("尝试连接备用端口8889...");
                        client.Connect("127.0.0.1", 8889);
                        // 等待连接状态更新
                        Thread.Sleep(2000);
                    }
                    // 延迟获取本地端点，确保它已经完全设置好
                    Thread.Sleep(500);
                    localEndPoint = client.LocalEndPoint;
                    Console.WriteLine($"存储本地端点: {localEndPoint}");
                }
                catch (Exception ex2)
                {
                    AddServerMessage($"连接备用端口失败: {ex2.Message}");
                }
            }
        }

        private string GetServerIP()
        {
            // 创建一个简单的输入对话框
            Form inputForm = new Form();
            inputForm.Text = "服务器设置";
            inputForm.Size = new Size(400, 180);
            inputForm.StartPosition = FormStartPosition.CenterScreen;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;
            
            Label label = new Label();
            label.Text = "请输入服务器地址 (IP或域名):";
            label.Location = new Point(20, 20);
            label.Size = new Size(350, 20);
            inputForm.Controls.Add(label);
            
            TextBox textBox = new TextBox();
            textBox.Text = "127.0.0.1";
            textBox.Location = new Point(20, 45);
            textBox.Size = new Size(350, 20);
            inputForm.Controls.Add(textBox);
            
            Label tipLabel = new Label();
            tipLabel.Text = "示例: 192.168.1.100 或 domain.com:8888";
            tipLabel.Location = new Point(20, 70);
            tipLabel.Size = new Size(350, 20);
            tipLabel.ForeColor = Color.Gray;
            inputForm.Controls.Add(tipLabel);
            
            Button okButton = new Button();
            okButton.Text = "确定";
            okButton.Location = new Point(240, 100);
            okButton.Size = new Size(80, 25);
            okButton.DialogResult = DialogResult.OK;
            inputForm.Controls.Add(okButton);
            
            Button cancelButton = new Button();
            cancelButton.Text = "取消";
            cancelButton.Location = new Point(150, 100);
            cancelButton.Size = new Size(80, 25);
            cancelButton.DialogResult = DialogResult.Cancel;
            inputForm.Controls.Add(cancelButton);
            
            inputForm.AcceptButton = okButton;
            inputForm.CancelButton = cancelButton;
            
            DialogResult result = inputForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                return textBox.Text.Trim();
            }
            return "127.0.0.1";
        }



        private void OnClientConnected(string clientEndPoint)
        {
            Console.WriteLine($"客户端连接: {clientEndPoint}");

            // 添加到好友列表
            if (!connectedClients.Contains(clientEndPoint) && clientEndPoint != localEndPoint && !string.IsNullOrEmpty(localEndPoint))
            {
                // 确保不添加自己的地址到好友列表
                if (!clientEndPoint.Equals(localEndPoint, StringComparison.OrdinalIgnoreCase))
                {
                    connectedClients.Add(clientEndPoint);
                    UpdateFriendList();
                    Console.WriteLine($"添加用户到好友列表: {clientEndPoint}");
                }
                else
                {
                    Console.WriteLine($"跳过添加自己的地址: {clientEndPoint}");
                }
            }

            // 服务器消息置顶
            AddServerMessage($"客户端 {clientEndPoint} 已连接");
        }

        private void OnClientDisconnected(string clientEndPoint)
        {
            Console.WriteLine($"客户端断开: {clientEndPoint}");

            // 从好友列表移除
            if (connectedClients.Contains(clientEndPoint))
            {
                connectedClients.Remove(clientEndPoint);
                UpdateFriendList();
            }

            // 服务器消息置顶
            AddServerMessage($"客户端 {clientEndPoint} 已断开");
        }

        private void OnServerMessageReceived(string clientEndPoint, string message)
        {
            Console.WriteLine($"服务端收到消息: {message} 来自 {clientEndPoint}");

            // 显示聊天消息
            AddChatMessage($"{clientEndPoint}: {message}");
        }

        private void OnClientMessageReceived(string message)
        {
            Console.WriteLine($"客户端收到消息: {message}");

            // 处理用户列表消息
            if (message.StartsWith("USERLIST:"))
            {
                string clientEndPoint = message.Substring(9);
                // 确保不添加自己的地址到好友列表
                Console.WriteLine($"本地端点: {localEndPoint}, 收到的端点: {clientEndPoint}");
                if (!connectedClients.Contains(clientEndPoint) && !string.IsNullOrEmpty(localEndPoint))
                {
                    // 确保不添加自己的地址到好友列表
                    if (!clientEndPoint.Equals(localEndPoint, StringComparison.OrdinalIgnoreCase))
                    {
                        connectedClients.Add(clientEndPoint);
                        // 默认使用IP地址作为NickName
                        if (!clientNickNames.ContainsKey(clientEndPoint))
                        {
                            clientNickNames[clientEndPoint] = clientEndPoint;
                        }
                        UpdateFriendList();
                        Console.WriteLine($"添加用户到好友列表: {clientEndPoint}");
                    }
                    else
                    {
                        Console.WriteLine($"跳过添加自己的地址: {clientEndPoint}");
                    }
                }
                else
                {
                    Console.WriteLine($"跳过添加用户: {clientEndPoint}, 本地端点: {localEndPoint}");
                }
                return; // 不显示USERLIST消息在聊天框中
            }

            // 处理用户离开消息
            if (message.Contains("离开了聊天"))
            {
                // 提取离开的用户
                int startIndex = message.IndexOf("用户 ") + 3;
                int endIndex = message.IndexOf(" 离开了聊天");
                if (startIndex > 0 && endIndex > startIndex)
                {
                    string clientEndPoint = message.Substring(startIndex, endIndex - startIndex);
                    if (connectedClients.Contains(clientEndPoint))
                    {
                        connectedClients.Remove(clientEndPoint);
                        UpdateFriendList();
                        Console.WriteLine($"从好友列表移除用户: {clientEndPoint}");
                    }
                }
            }

            // 显示聊天消息
            if (message.Contains("加入了聊天") || message.Contains("离开了聊天"))
            {
                AddServerMessage(message);
            }
            else
            {
                AddChatMessage(message);
            }
        }

        private void OnConnectionStatusChanged(bool isConnected)
        {
            Console.WriteLine($"连接状态: {(isConnected ? "已连接" : "已断开")}");

            // 服务器消息置顶
            AddServerMessage($"连接状态: {(isConnected ? "已连接" : "已断开")}");
        }

        private void UpdateFriendList()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateFriendList));
                return;
            }

            lstFriends.Items.Clear();
            foreach (string client in connectedClients)
            {
                if (clientNickNames.ContainsKey(client))
                {
                    lstFriends.Items.Add(clientNickNames[client]);
                }
                else
                {
                    lstFriends.Items.Add(client);
                }
            }
        }

        private void AddServerMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddServerMessage), message);
                return;
            }

            // 服务器消息置顶（添加到文本开头）
            rtxtChat.SelectionStart = 0;
            rtxtChat.SelectionLength = 0;
            rtxtChat.SelectionColor = Color.Red;
            rtxtChat.SelectedText = $"[服务器] {DateTime.Now.ToString("HH:mm:ss")}: {message}\n";
            rtxtChat.SelectionColor = rtxtChat.ForeColor;
            rtxtChat.ScrollToCaret();
        }

        private void AddChatMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddChatMessage), message);
                return;
            }

            rtxtChat.AppendText($"{DateTime.Now.ToString("HH:mm:ss")}: {message}\n");
            rtxtChat.ScrollToCaret();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text.Trim();
            if (!string.IsNullOrEmpty(message) && client != null && client.IsConnected)
            {
                client.SendMessage(message);
                AddChatMessage($"我: {message}");
                txtMessage.Clear();
            }
        }

        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (client != null)
            {
                client.Disconnect();
            }

            if (server != null)
            {
                server.Stop();
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lstFriends_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void 个人信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 显示个人信息
            User loggedInUser = Program.LoggedInUser;
            if (loggedInUser != null)
            {
                string message = $"用户ID: {loggedInUser.Id}\n" +
                               $"用户名: {loggedInUser.UserName}\n" +
                               $"昵称: {loggedInUser.NickName}\n" +
                               $"手机号: {loggedInUser.Phone}";
                MessageBox.Show(message, "个人信息", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("未获取到用户信息", "个人信息", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void 修改ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 打开账号修改对话框
            User loggedInUser = Program.LoggedInUser;
            if (loggedInUser != null)
            {
                FrmAccountModify frmModify = new FrmAccountModify(loggedInUser);
                frmModify.ShowDialog();
            }
            else
            {
                MessageBox.Show("未获取到用户信息", "账号修改", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
