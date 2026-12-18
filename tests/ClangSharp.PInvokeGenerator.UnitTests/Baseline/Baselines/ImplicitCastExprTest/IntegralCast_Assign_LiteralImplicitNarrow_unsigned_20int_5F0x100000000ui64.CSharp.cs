namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM()
        {
            uint v;

            v = unchecked((uint)(0x100000000UL));
        }
    }
}
