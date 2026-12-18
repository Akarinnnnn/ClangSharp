namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM([NativeTypeName("unsigned long long")] ulong x)
        {
            long v;

            v = (long)(x);
        }
    }
}
