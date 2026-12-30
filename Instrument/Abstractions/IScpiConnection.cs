using System;


//组合优于继承

namespace SharpKit.Instrument;

public interface IScpiConnection:IDisposable
{
    void Connect();
    void Disconnect();
    public string WriteDelayMs{ get; set;}
    public string ReadDelayMs{ get; set;}
    void Write(string cmd);
    string Read(string cmd);
    
    byte[] ReadRaw(string cmd);
}
