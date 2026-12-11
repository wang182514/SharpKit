namespace SharpKit
{
    public static class Binary
    {
        //位运算实现加法
        public static int Add(int a, int b)
        {
            int current_digit = 0b0;
            int carry = 0b0;
            current_digit = a^b;
            carry = (a&b)<<1;
            
            if (carry != 0b0)
                return Add(current_digit, carry);
            else
                return current_digit;
        }
        //取相反数
        public static int Negate(int a)
        {
            return Add(~a,1);
        }
        //位运算实现减法
        public static int Subtract(int a,int b)
        {
            return Add(a, Negate(b));
        }
        //位运算实现乘法
        public static int Multiply(int a,int b)
        {
            int result = 0;
            int cnt = 0;
            byte mask = 0b0000_0001;
            while (cnt < 32)
            {
                // result = Add(result,((mask<<cnt)&b&a)<<cnt);
                if((b>>cnt&mask) == 0b0000_0001)
                {
                    result += a<<cnt;
                }
                cnt++;
            }
            return result;
        }
        //打印二进制字符串,第二个参数用于表示是否含有下划线
        public static void Bit(int a,bool hasUnderscore = true)
        {
            Console.Write($"十进制原值：{a}");
            Console.Write("，二进制表示：");
            for(int i = 31;i>=0;i--)
            {
                Console.Write((a>>i&0b0000_0001) == 0b0000_0001 ? '1':'0');
                if(i%4 == 0 && i != 0 && hasUnderscore) Console.Write('_');
            }
            Console.WriteLine();
        }

        
    }
}
