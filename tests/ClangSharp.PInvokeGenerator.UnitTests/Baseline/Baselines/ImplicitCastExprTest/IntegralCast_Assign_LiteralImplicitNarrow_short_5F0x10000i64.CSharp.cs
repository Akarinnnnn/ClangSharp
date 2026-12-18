namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM()
        {
            short v;

            v = unchecked((short)(0x10000L));
        }
    }
}
