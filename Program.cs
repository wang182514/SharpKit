using static System.Console;
using SharpKit.Instrument;

namespace SharpKit;

class Program
{
    public static async Task Main(string[] args)
    {

        // Chapter4.NullOperator.m();
        // Chapter4.Tuple.m();
        // WriteLine(Binary.Add(-5,3));
        // WriteLine(12&7);
        // foreach (int i in new int[]{1,2,3,4,5,6}) WriteLine(i);

        // Chapter5.Ref.m();
        // WriteLine(Binary.Subtract(5,3));
        // byte a = 0b0000_0001;
        // byte b = 0b0000_0010;
        // WriteLine(Binary.Subtract(a,b).GetType());
        // WriteLine(Binary.Multiply(-9,-4));
        // Binary.Bit(-9);

        // var psw = new PSW8027("192.168.1.18",2268);
        // psw.Connect();
        // psw.SetVoltage(15.01);
        // psw.SetOutput(true);
        // Thread.Sleep(3000);
        // psw.Off();
        // psw.Dispose();

        // var vna = new SNA6142A("192.168.1.22");
        // vna.Connect();
        // vna.Send(":SYSTem:PRESet");
        // vna.SingleSweep();
        // vna.SingleSweep();
        // vna.SaveS2P(@"D:\data\ka.s2p");   // 机器读
        // vna.SaveCsv(@"D:\data\ka.csv");   // 人读，Excel 双击打开
        // vna.Disconnect();

        var psw = new TcpConnection("192.168.1.18",2268);
        var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(3000));
        await psw.ConnectAsync(cts.Token);

        psw.Write("OUTP ON\n");
        System.Threading.Thread.Sleep(3000);
        psw.Write("OUTP 0\n");
        


        
    }
}

