namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM()
        {
            byte v;

            v = unchecked((byte)(0x100UL));
        }
    }
}
