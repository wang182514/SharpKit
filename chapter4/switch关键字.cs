namespace SharpKit.Chapter4;
public class SwitchKeyword
{
    public static void m()
    {
        object obj = 123;
        switch (obj)
        {
            case int n when n > 0:
                Console.WriteLine("正整数");
                break;
            case string s when s.Length > 5:
                Console.WriteLine("长字符串");
                break;
            case float f when f <0:
                Console.WriteLine("负浮点数");
                break;
        }
        // #warning "这段代码有问题，编译器会提示警告"
    }
}
