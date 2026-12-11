namespace SharpKit
{
    public static class Logic
    {
        public static bool and(bool a,bool b)
        {
            return a && b;
        }
        public static bool or(bool a,bool b)
        {
            return a || b;
        }
        public static bool not(bool a)
        {
            return !a;
        }
        public static bool xor(bool a,bool b)
        {
            return a ^ b;
        }
        public static bool xnor(bool a,bool b)
        {
            return !(a ^ b);
        }
        public static bool nor(bool a,bool b)
        {
            return !(a || b);
        }
        public static bool nand(bool a,bool b)
        {
            return !(a && b);
        }
    }
}
