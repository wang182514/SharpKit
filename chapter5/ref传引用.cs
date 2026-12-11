namespace SharpKit.Chapter5;

public class Ref{
    public static void m()
    {
        string first = "hello";
        string last = "goodbye";
        Console.WriteLine($"first:{first},last:{last}");
        Swap(ref first,ref last);
        Console.WriteLine($"first:{first},last:{last}");
    }
    
    public static void Swap(ref string first,ref string last)
    {
        (first,last) = (last,first);
        return;
    }
}
