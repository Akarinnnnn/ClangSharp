namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM([NativeTypeName("unsigned int")] uint x)
        {
            int v;

            v = (int)(x);
        }
    }
}
