namespace SharpKit.Instrument;
//固纬PSW8027E直流电源类，用于个人学习
using System.Net.Sockets;
using System.Text;
using static System.Console;
public static class PSW8027
{
    //构造函数
    //连接函数
    //断开函数
    //发送tcp指令函数

    public static void m()
    {
        string ip = "192.168.1.18";
        int port = 2268;
        using var client = new TcpClient();
        client.ReceiveTimeout = 3000; // 设置接收超时时间为3秒
        client.SendTimeout = 3000; // 设置发送超时时间为3秒
        client.Connect(ip, port);
        WriteLine("连接成功");

        NetworkStream stream = client.GetStream();

        // string cmd = "*IDN?\n";
        // byte[] sendBytes = Encoding.ASCII.GetBytes(cmd);
        // stream.Write(sendBytes,0,sendBytes.Length);
        // WriteLine($"发送指令：{cmd.Trim()}");

        Send(stream,":OUTP 1");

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
    
    public static void Send(NetworkStream stream,string cmd)
    {
        //如果传入的cmd没有换行符，则在末尾添加换行符
        if(!cmd.EndsWith('\n')) cmd += "\n";
        
        byte[] sendBytes = Encoding.ASCII.GetBytes(cmd);
        stream.Write(sendBytes,0,sendBytes.Length);
        WriteLine($"发送指令：{cmd.Trim()}");
    }
}