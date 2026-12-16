using static System.Console;
using SharpKit.Instrument;

namespace SharpKit;

class Program
{
    public static void Main(string[] args)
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
        var psw = new PSW8027("192.168.1.18",2268);
        psw.Connect();
        psw.SetVoltage(15.01);
        psw.SetOutput(true);
        
        //延时3秒
        Thread.Sleep(3000);
        psw.Off();
        psw.Dispose();
        
    }
}

