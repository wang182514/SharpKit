namespace SharpKit.Chapter4
{
    public class NullOperator
    {
        public static void m()
        {
            //条件操作符？:
            Console.WriteLine($"{(true ? 1:2)}"); 
            //空合并操作符
            Console.WriteLine($"{null ?? "Value is null"}"); 
            //空条件访问操作符
            string? str = null; 
            Console.WriteLine($"{str?.Length}");//str为null时，?.返回null，而不是抛出异常
            return;
        }
    }
}


