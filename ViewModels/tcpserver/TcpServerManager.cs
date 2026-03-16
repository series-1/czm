using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

// 统一到你的tcpserver文件夹对应的命名空间
namespace ViewModels.tcpserver
{
    /// <summary>
    /// TCP服务端管理器（适配WPF + C#7.3）
    /// </summary>
    public class TcpServerManager
    {
        // 监听端口（和AutoID Keyboard Wedge匹配）
        private const int ListenPort = 9004;
        // 移除?修饰符，适配C#7.3
        private TcpListener _tcpListener = null;
        private bool _isListening = false;

        // 移除?修饰符，适配C#7.3
        public event Action<string> OnDataReceived;
        public event Action<string> OnClientStatusChanged;

        /// <summary>
        /// 启动TCP服务端（异步，不阻塞UI）
        /// </summary>
        public async Task StartServerAsync()
        {
            if (_isListening)
            {
                OnClientStatusChanged?.Invoke("TCP服务端已在运行，无需重复启动");
                return;
            }

            try
            {
                _tcpListener = new TcpListener(IPAddress.Any, ListenPort);
                _tcpListener.Start();
                _isListening = true;
                OnClientStatusChanged?.Invoke($"TCP服务端已启动，监听端口：{ListenPort}");

                while (_isListening)
                {
                    var client = await _tcpListener.AcceptTcpClientAsync();
                    OnClientStatusChanged?.Invoke("新客户端已连接");
                    _ = HandleClientAsync(client);
                }
            }
            catch (Exception ex)
            {
                OnClientStatusChanged?.Invoke($"服务端异常：{ex.Message}");
                StopServer();
            }
        }

        /// <summary>
        /// 停止TCP服务端
        /// </summary>
        public void StopServer()
        {
            _isListening = false;
            // 替换?为null判断，适配C#7.3
            if (_tcpListener != null)
            {
                _tcpListener.Stop();
            }
            OnClientStatusChanged?.Invoke("TCP服务端已停止");
        }

        /// <summary>
        /// 处理客户端通信
        /// </summary>
        private async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            using (var networkStream = client.GetStream())
            {
                var buffer = new byte[1024];
                try
                {
                    while (_isListening && client.Connected)
                    {
                        int bytesRead = await networkStream.ReadAsync(buffer, 0, buffer.Length);
                        if (bytesRead == 0)
                        {
                            OnClientStatusChanged?.Invoke("客户端已断开连接");
                            break;
                        }

                        // 接收TCP数据（编码可根据你的设备调整，比如ASCII）
                        string receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        // 触发数据接收事件，供页面接收
                        OnDataReceived?.Invoke(receivedData);

                        // 可选：给客户端回复确认
                        string response = $"已接收：{receivedData}";
                        byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                        await networkStream.WriteAsync(responseBytes, 0, responseBytes.Length);
                    }
                }
                catch (IOException ex)
                {
                    OnClientStatusChanged?.Invoke($"客户端通信异常：{ex.Message}");
                }
            }
        }

        /// <summary>
        /// 安全更新UI（跨线程更新WPF UI必须用Dispatcher）
        /// </summary>
        public void UpdateUi(Action action)
        {
            Application.Current.Dispatcher.Invoke(action);
        }
    }
}