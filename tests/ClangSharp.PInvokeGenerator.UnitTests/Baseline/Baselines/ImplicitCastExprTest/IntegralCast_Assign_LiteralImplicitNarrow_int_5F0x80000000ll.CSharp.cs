namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM()
        {
            int v;

            v = unchecked((int)(0x80000000L));
        }
    }
}
