//固纬PSW8027E直流电源类，用于个人学习
using System.Net.Sockets;
using System.Text;
using static System.Console;

namespace SharpKit.Instrument;

public  class PSW8027:IDisposable
{
    // 仪器硬件硬参数（对外可查，外部不能乱改）
    public static double HardwareMaxVoltage { get; } = 84.0;
    public static double HardwareMaxCurrent { get; } = 28.0;
    public static double HardwareMaxPower { get; } = 720.0;

    //仪器通信参数
    public string Ip{get;set;}
    public int Port{get;set;}
    public int Timeout{get;set;} = 3000;

    //仪器状态参数
    public string? Idn{get;private set;}
    public bool IsConnected{get;private set;} = false;
    public double MaxVoltage{get;set;} = 24;
    public double MaxCurrent{get;set;} = 10;

    private NetworkStream? _stream;
    private TcpClient? _client;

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
        Disconnect();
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
            Disconnect();
            throw new Exception($"连接直流电源失败{Ip}:{Port},Socket错误码{ex.SocketErrorCode}");
        }
        catch(Exception ex)
        {
            Disconnect();
            throw new Exception($"连接直流电源失败{Ip}:{Port},错误信息:{ex.Message}");
        }
        Idn = Query("*IDN?");
        IsConnected = true;
        WriteLine($"连接成功，设备IDN：{Idn}");
        
    }

    public void Disconnect()
    {
        try
        {
            _stream?.Close();
            _stream?.Dispose();
        }
        catch{}

        try
        {
            _client?.Close();
            _client?.Dispose();
        }
        catch{}

        finally
        {
            _client = null;
            IsConnected = false;
        }
        
        
    }


    public void SetOutput(bool on)
    {
        Send($"OUTP {(on ? "ON":"OFF")}");
    }
    public void On() => SetOutput(true);
    public void Off() => SetOutput(false);

    public void SetVoltage(double volt,bool Check = false)
    {
        if(volt > MaxVoltage || volt < 0)
        {
            throw new ArgumentOutOfRangeException($"V{volt}V超限,当前设定最大电压为{MaxVoltage} V");
        }
        Send($":SOUR:VOLT {volt}");
    }

    public void SetCurrent(double curr,bool Check = false)
    {
        if(curr > MaxCurrent || curr < 0)
        {
            throw new IndexOutOfRangeException($"V{curr}A超限,当前设定最大电流为{MaxCurrent}A ");
        }
        Send($":SOUR:CURR {curr}");
    }
    
   public double GetVoltage()
    {
        string voltString = Query(":MEAS:VOLT?");
        string valueName = "电压";
        return ParseScpiDouble(voltString,valueName);
    }
   public double GetCurrent()
    {
        string currString = Query(":MEAS:CURR?");
        string valueName = "电流";
        return ParseScpiDouble(currString,valueName);
    }

    // public double MeasureVolt
    /// <summary>发送SCPI指令</summary>
    /// <returns>void</returns>    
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

    /// <summary>
    /// 清理资源，关闭网络流和客户端连接
    /// </summary>
    public void Dispose()
    {
        // _stream?.Dispose();
        // _stream = null;
        // _client?.Dispose();
        // _client = null;
        Disconnect();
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
    
    public static double ParseScpiDouble(string rawResponse,string valueName)
    {
        if(string.IsNullOrWhiteSpace(rawResponse))
            throw new FormatException($"读取到的{valueName}为空");

        if(!double.TryParse(rawResponse.Trim(),out double value) || !double.IsFinite(value))
        {
            throw new FormatException($"读取到的{valueName}无效：\"{rawResponse}\"");
        }
        return value;
    }

    // 格式化指令，确保指令以换行符结尾
    private string FormatCommand(string cmd)
    {
        if(!cmd.EndsWith('\n')) cmd += "\n";
        return cmd;
    }

}