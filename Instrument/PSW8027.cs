namespace SharpKit.Instrument;
//固纬PSW8027E直流电源类，用于个人学习
using System.Net.Sockets;
using System.Text;
using static System.Console;
public  class PSW8027
{
    public string Ip{get;set;}
    public int Port{get;set;}
    public int Timeout{get;set;} = 3000;
    public string? Idn{get;private set;}
    private NetworkStream _stream;
    private TcpClient _client;

    //构造函数
    public PSW8027(string ip,int port = 2268)
    {
        (Ip,Port) = ValidateIpPort(ip,port);
    }

    /// <summary>
    /// 连接到PSW8027设备
    /// </summary>
    public void Connect()
    {

        try
        {
            _client = new TcpClient();
            _client.ReceiveTimeout = Timeout; // 设置接收超时时间为3秒
            _client.SendTimeout = Timeout; // 设置发送超时时间为3秒
            _client.Connect(Ip,Port);

            _stream = _client?.GetStream();
        }
        catch(SocketException ex)
        {
            Dispose();
            throw new Exception($"连接直流电源失败{Ip}:{Port},Socket错误码{ex.SocketErrorCode}");
        }
        catch(Exception ex)
        {
            Dispose();
            throw new Exception($"连接直流电源失败{Ip}:{Port},错误信息:{ex.Message}");
        }
        Idn = Query("*IDN?");
        WriteLine($"连接成功，设备IDN：{Idn}");

    }

    static void m()
    {
        string ip = "192.168.1.18";
        int port = 2268;
        using var client = new TcpClient();
        client.ReceiveTimeout = 3000; // 设置接收超时时间为3秒
        client.SendTimeout = 3000; // 设置发送超时时间为3秒
        client.Connect(ip, port);
        WriteLine("连接成功");

        NetworkStream stream = client.GetStream();


        // byte[] recvBytes = new byte[1024];
        // //从网络流里读取数据，最多读 count 个字节，存进 buffer 数组的第 offset 个位置，并返回实际读到了 bytesRead 个字节
        // int bytesRead = stream.Read(recvBytes,0,recvBytes.Length);
        // string reply = Encoding.ASCII.GetString(recvBytes,0,bytesRead);
        // WriteLine($"接收回复：{reply.Trim()}");



        // try
        // {
        //     using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        //     await client.ConnectAsync(ip, port, timeout.Token);
        //     WriteLine($"连接成功：{ip}:{port}");
        // }
        // catch (OperationCanceledException)
        // {
        //     WriteLine($"连接超时：无法在 3 秒内连接到 {ip}:{port}");
        // }
        // catch (SocketException ex)
        // {
        //     WriteLine($"连接失败：{ip}:{port}，Socket 错误码 {ex.SocketErrorCode}");
        // }
    }

    /// <summary>
    /// 计算两个整数的和
    /// </summary>
    /// <param name="cmd">要发送的指令</param>
    /// <returns>无return</returns>    
    public void Send(string cmd,bool printCmd = false)
    {
        cmd = FormatCommand(cmd);
        byte[] sendBytes = Encoding.ASCII.GetBytes(cmd);
        _stream.Write(sendBytes,0,sendBytes.Length);
        if(printCmd) WriteLine($"发送指令：{cmd.Trim()}");
    }
    
    public string Query(string cmd,bool printCmd = false)
    {
        Send(cmd);
        // Implementation for querying response would go here
        byte[] recvBytes = new byte[1024];
        //从网络流里读取数据，最多读 count 个字节，存进 buffer 数组的第 offset 个位置，并返回实际读到了 bytesRead 个字节
        int readBytes = _stream.Read(recvBytes,0,recvBytes.Length);
        string reply = Encoding.ASCII.GetString(recvBytes,0,readBytes);
        if (printCmd) WriteLine($"接收回复：{reply.Trim()}");
        return reply.Trim();
    }

    public void Dispose()
    {
        _stream?.Dispose();
        _stream = null;
        _client?.Dispose();
        _client = null;
    }

    private static (string Ip,int Port) ValidateIpPort(string ip, int port)
    {
        if(string.IsNullOrWhiteSpace(ip))
            throw new ArgumentException("Ip地址不能为空");
        
        if(!System.Net.IPAddress.TryParse(ip.Trim(),out var _))
            throw new ArgumentException("Ip地址格式不正确!!!");
        
        if(port <1 || port > 65535)
            throw new ArgumentException("端口号必须在1-65535之间");
        
        return (ip.Trim(),port);
    }
    /// <summary>
    /// 清理资源，关闭网络流和客户端连接
    /// </summary>


    // 格式化指令，确保指令以换行符结尾
    private string FormatCommand(string cmd)
    {
        if(!cmd.EndsWith('\n')) cmd += "\n";
        return cmd;
    }

}