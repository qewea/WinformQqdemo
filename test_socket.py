import socket
import time

# 测试连接到本地服务器
try:
    print("测试连接到本地服务器...")
    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    s.settimeout(5)
    s.connect(('127.0.0.1', 8888))
    print("成功连接到服务器！")
    s.send(b"测试消息")
    data = s.recv(1024)
    print(f"收到服务器响应: {data.decode()}")
    s.close()
except Exception as e:
    print(f"连接失败: {e}")

# 检查端口是否开放
print("\n检查端口8888是否开放...")
try:
    s = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
    s.settimeout(2)
    result = s.connect_ex(('127.0.0.1', 8888))
    if result == 0:
        print("端口8888已开放")
    else:
        print("端口8888未开放")
    s.close()
except Exception as e:
    print(f"检查端口失败: {e}")
