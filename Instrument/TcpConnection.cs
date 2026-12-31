using System;
using System.Net.Sockets;
using System.Text;

namespace SharpKit.Instrument;

public class TcpConnection:IScpiConnection
{
    private string _ip = "192.168.1.1";
    private int _port = 2268;
    private readonly int _timeoutMs;
    public bool IsConnected{get;set;}

    public string Ip
    {
        get =>_ip;
        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ip地址不能为空");
        
            if(!System.Net.IPAddress.TryParse(value?.Trim(),out var _))
                throw new ArgumentException("Ip地址格式不正确!!!");

            _ip = value;
        }
    }
    public int Port
    {
        get =>_port;
        set
        {
            if(value <1 || value > 65535)
                throw new ArgumentException("端口号必须在1-65535之间");
        }

    }
    
    private TcpClient? _tcp;
    private Stream? _stream;


    public double WriteDelayMs{get;set;} = 10;
    public double ReadDelayMs{get;set;} = 10;

    public TcpConnection(string ip,int port)
    {
        _ip = ip;
        _port = port;
    }

    //类实现接口方法时，默认不能用比它更严格的访问权限。
    public async Task ConnectAsync(CancellationToken token)
    {
        Disconnect();

        _tcp = new TcpClient
        {
            SendTimeout = _timeoutMs,
            ReceiveTimeout = _timeoutMs
        };

        // var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(3000));
        // 异步连接，UI 保持响应
        await _tcp.ConnectAsync(_ip, _port, token);
        _stream = _tcp.GetStream();
        if(_stream != null)
            Console.WriteLine("666");
        
    }
    public async Task Disconnect()
    {
        
    }
    
    public void Write(string cmd)
    {
        // byte[] bytes = Encoding.ASCII.GetBytes(cmd);
        // _stream.Write(bytes,0,bytes.Length);
        if(!cmd.EndsWith('\n')) cmd+='\n';
        byte[] sendBytes = Encoding.ASCII.GetBytes(cmd);
        _stream.Write(sendBytes,0,sendBytes.Length);
        Console.WriteLine($"发送指令：{cmd.Trim()}");
        
    }

    public string Read(string cmd)
    {
        return "";
    }

    public byte[] ReadRaw(string cmd)
    {
        // return Array.Empty<byte>();
        return [];
    }

    public async Task Dispose()
    {
        await Disconnect();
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
}
