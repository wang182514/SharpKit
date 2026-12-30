using System;

namespace SharpKit.Instrument;

public class TcpConnection:IScpiConnection
{
    public double WriteDelayMs{get;set;} = 10;
    public double ReadDelayMs{get;set;} = 10;
    //类实现接口方法时，默认不能用比它更严格的访问权限。
    public void Connect()
    {
        
    }
    public void Disconnect()
    {
        
    }
    
    public void Write(string cmd)
    {
        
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

    public void Dispose()
    {
        
    } 
}
