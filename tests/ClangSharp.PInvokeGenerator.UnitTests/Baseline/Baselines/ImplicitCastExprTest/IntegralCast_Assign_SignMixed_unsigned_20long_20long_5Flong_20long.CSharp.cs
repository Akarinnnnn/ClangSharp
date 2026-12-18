namespace ClangSharp.Test
{
    public static partial class Methods
    {
        public static void TestM([NativeTypeName("long long")] long x)
        {
            ulong v;

            v = (ulong)(x);
        }
    }
}
