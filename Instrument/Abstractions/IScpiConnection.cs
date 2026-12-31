using System;


//组合优于继承

namespace SharpKit.Instrument;

public interface IScpiConnection:IDisposable
{
    // void Connect();
    public bool IsConnected{get;}
    public Task ConnectAsync(CancellationToken token);
    public Task DisconnectAsync();
    public double WriteDelayMs{ get; set;}
    public double ReadDelayMs{ get; set;}
    void Write(string cmd);
    string Read(string cmd);
    
    byte[] ReadRaw(string cmd);
}
