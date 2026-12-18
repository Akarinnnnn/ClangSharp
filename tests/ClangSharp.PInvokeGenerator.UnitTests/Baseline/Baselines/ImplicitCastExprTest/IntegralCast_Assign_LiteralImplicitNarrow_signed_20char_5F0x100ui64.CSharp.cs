namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM()
        {
            sbyte v;

            v = unchecked((sbyte)(0x100UL));
        }
    }
}
