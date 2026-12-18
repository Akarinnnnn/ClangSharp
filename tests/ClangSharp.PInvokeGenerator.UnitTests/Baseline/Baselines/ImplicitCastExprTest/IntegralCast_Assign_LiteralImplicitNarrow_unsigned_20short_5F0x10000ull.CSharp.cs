namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM()
        {
            ushort v;

            v = unchecked((ushort)(0x10000UL));
        }
    }
}
