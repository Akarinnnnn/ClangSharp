// Copyright (c) .NET Foundation and Contributors. All Rights Reserved. Licensed under the MIT License (MIT). See License.md in the repository root for more information.

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;

namespace ClangSharp.UnitTests.Baseline;

#pragma warning disable IDE1006 // ignore `Async` postfix as other testm does

[TestFixtureSource(nameof(CSharpOnlyVariants))]
public class ImplicitCastExprTest(BaselineVariant variant) : BaselineTest(variant)
{
    private const string MsvcExtensionsSkippedMessage = "Tests with MSVC suffix extension is only running on Windows triplets.";

    protected override string Area => nameof(ImplicitCastExprTest);

    [Test]
    [TestCase("unsigned int", "int")]
    [TestCase("unsigned long long", "long long")]
    [TestCase("int", "unsigned int")]
    [TestCase("long long", "unsigned long long")]
    public async Task IntegralCast_VarDecl_SignMixed(string varType, string declRefType)
    {
        var testCppCode =
            $@"void TestM({declRefType} x)
{{
    {varType} v = x;
}}
";

        // await has better stack info if failed.
        await ValidateAsync(null, testCppCode, discriminator: $"{varType}_{declRefType}").ConfigureAwait(false);
    }

    [Test]
    [TestCase("unsigned int", "int")]
    [TestCase("unsigned long long", "long long")]
    [TestCase("int", "unsigned int")]
    [TestCase("long long", "unsigned long long")]
    public async Task IntegralCast_Assign_SignMixed(string varType, string declRefType)
    {
        var testCppCode =
            $@"void TestM({declRefType} x)
{{
    {varType} v;
    v = x;
}}
";

        await ValidateAsync(null, testCppCode, discriminator: $"{varType}_{declRefType}").ConfigureAwait(false);
    }

    [Test]
    // msvc specific tests
    [TestCase("unsigned int", "0ui64", true)]
    [TestCase("unsigned int", "42ui64", true)]
    [TestCase("unsigned int", "0x100000000ui64", true)] // overflow
    [TestCase("unsigned short", "0ui64", true)]
    [TestCase("unsigned short", "42ui64", true)]
    [TestCase("unsigned short", "0x10000ui64", true)] // overflow
    [TestCase("unsigned char", "0ui64", true)]
    [TestCase("unsigned char", "42ui64", true)]
    [TestCase("unsigned char", "0x100ui64", true)] // overflow
    [TestCase("int", "0i64", true)]
    [TestCase("int", "42i64", true)]
    [TestCase("int", "0x100000000ui64", true)] // unsigned positive overflow
    [TestCase("int", "0x80000000i64", true)] // signed positive overflow
    [TestCase("short", "0ui64", true)]
    [TestCase("short", "42ui64", true)]
    [TestCase("short", "0x8000ui64", true)] // unsigned positive overflow
    [TestCase("short", "0x10000i64", true)] // signed positive overflow
    [TestCase("signed char", "0ui64", true)]
    [TestCase("signed char", "42ui64", true)]
    [TestCase("signed char", "0x100ui64", true)] // unsigned positive overflow
    [TestCase("signed char", "0x80i64", true)] // signed positive overflow
    // tests running on all triplets
    [TestCase("unsigned int", "0ull")]
    [TestCase("unsigned int", "42ull")]
    [TestCase("unsigned int", "0x100000000ull")] // overflow
    [TestCase("unsigned short", "0ull")]
    [TestCase("unsigned short", "42ull")]
    [TestCase("unsigned short", "0x10000ull")] // overflow
    [TestCase("unsigned char", "0ull")]
    [TestCase("unsigned char", "42ull")]
    [TestCase("unsigned char", "0x100ull")] // overflow
    [TestCase("int", "0ll")]
    [TestCase("int", "42ll")]
    [TestCase("int", "0x100000000ull")] // unsigned positive overflow
    [TestCase("int", "0x80000000ll")] // signed positive overflow
    [TestCase("short", "0ull")]
    [TestCase("short", "42ull")]
    [TestCase("short", "0x8000ull")] // unsigned positive overflow
    [TestCase("short", "0x10000ll")] // signed positive overflow
    [TestCase("signed char", "0ull")]
    [TestCase("signed char", "42ull")]
    [TestCase("signed char", "0x100ull")] // unsigned positive overflow
    [TestCase("signed char", "0x80ll")] // signed positive overflow
    [TestCase("int", "-1")] // neg fit
    [TestCase("short", "-1")] // neg fit
    [TestCase("signed char", "-1")] // neg fit
    // intentionally ignored ulong and long, (U)Int128 can't be handled by CXEvalResult.As[IntegralValue]
    // also ignored negative overflows, explained below
    public async Task IntegralCast_VarDecl_LiteralImplicitNarrow(string varType, string expr, bool msvcSuffixExtension = false)
    {
        if (msvcSuffixExtension && Variant.Os != BaselineOs.Windows)
        {
            Assert.Inconclusive(MsvcExtensionsSkippedMessage);
            return;
        }

        var testCppCode =
            $@"void TestM()
{{
    {varType} v = {expr};
}}
";

        await ValidateAsync(null, testCppCode, discriminator: $"{varType}_{expr}").ConfigureAwait(false);
    }

    [Test]
    // msvc specific tests
    [TestCase("unsigned int", "0ui64", true)]
    [TestCase("unsigned int", "42ui64", true)]
    [TestCase("unsigned int", "0x100000000ui64", true)] // overflow
    [TestCase("unsigned short", "0ui64", true)]
    [TestCase("unsigned short", "42ui64", true)]
    [TestCase("unsigned short", "0x10000ui64", true)] // overflow
    [TestCase("unsigned char", "0ui64", true)]
    [TestCase("unsigned char", "42ui64", true)]
    [TestCase("unsigned char", "0x100ui64", true)] // overflow
    [TestCase("int", "0i64", true)]
    [TestCase("int", "42i64", true)]
    [TestCase("int", "0x100000000ui64", true)] // unsigned positive overflow
    [TestCase("int", "0x80000000i64", true)] // signed positive overflow
    [TestCase("short", "0ui64", true)]
    [TestCase("short", "42ui64", true)]
    [TestCase("short", "0x8000ui64", true)] // unsigned positive overflow
    [TestCase("short", "0x10000i64", true)] // signed positive overflow
    [TestCase("signed char", "0ui64", true)]
    [TestCase("signed char", "42ui64", true)]
    [TestCase("signed char", "0x100ui64", true)] // unsigned positive overflow
    [TestCase("signed char", "0x80i64", true)] // signed positive overflow
    // tests running on all triplets
    [TestCase("unsigned int", "0ull")]
    [TestCase("unsigned int", "42ull")]
    [TestCase("unsigned int", "0x100000000ull")] // overflow
    [TestCase("unsigned short", "0ull")]
    [TestCase("unsigned short", "42ull")]
    [TestCase("unsigned short", "0x10000ull")] // overflow
    [TestCase("unsigned char", "0ull")]
    [TestCase("unsigned char", "42ull")]
    [TestCase("unsigned char", "0x100ull")] // overflow
    [TestCase("int", "0ll")]
    [TestCase("int", "42ll")]
    [TestCase("int", "0x100000000ull")] // unsigned positive overflow
    [TestCase("int", "0x80000000ll")] // signed positive overflow
    [TestCase("short", "0ull")]
    [TestCase("short", "42ull")]
    [TestCase("short", "0x8000ull")] // unsigned positive overflow
    [TestCase("short", "0x10000ll")] // signed positive overflow
    [TestCase("signed char", "0ull")]
    [TestCase("signed char", "42ull")]
    [TestCase("signed char", "0x100ull")] // unsigned positive overflow
    [TestCase("signed char", "0x80ll")] // signed positive overflow
    [TestCase("int", "-1")] // neg fit
    [TestCase("short", "-1")] // neg fit
    [TestCase("signed char", "-1")] // neg fit
    // intentionally ignored ulong and long, (U)Int128 can't be handled by CXEvalResult.As[IntegralValue]
    // also ignored negative overflows, explained below
    public async Task IntegralCast_Assign_LiteralImplicitNarrow(string varType, string expr, bool msvcSuffixExtension = false)
    {
        if (msvcSuffixExtension && Variant.Os != BaselineOs.Windows)
        {
            Assert.Inconclusive(MsvcExtensionsSkippedMessage);
            return;
        }

        var testCppCode =
            $@"void TestM()
{{
    {varType} v;
    v = {expr};
}}
";

        await ValidateAsync(null, testCppCode, discriminator: $"{varType}_{expr}").ConfigureAwait(false);
    }

#if false
    // are there any wildfield negative overflow usages exists?????? skip them for now as they always cause warning after std=c++17.
    [TestCase("unsigned char", "0x100ui64")]
    [TestCase("unsigned short", "0x10000ui64")]
    [TestCase("unsigned int", "0x100000000ui64")]
    [TestCase("signed char", "0x100ui64")]
    [TestCase("short", "0x10000ui64")]
    [TestCase("int", "0x100000000ui64")]
    public async Task IntegralCast_Assign_UnaryNegOverflowLiteral(string varType, string positiveOverflownLiteral, bool msvcSuffixExtension = false)
    {
        if (msvcSuffixExtension && Variant.Os != BaselineOs.Windows)
        {
            Assert.Inconclusive("Tests with MSVC suffix extension is only running on Windows triplets");
            return;
        }

        var testCppCode =
    $@"void TestM()
{{
    {varType} v;
    v = -{positiveOverflownLiteral};
}}
";
        await ValidateAsync(null, testCppCode, discriminator: $"{varType}_{positiveOverflownLiteral}", verifyDiagnostics: static (diags) => {
            Assert.That(diags, Has.Exactly(1).Count);
            var actualFirstWarn = diags.FirstOrDefault(d => d.Level is DiagnosticLevel.Warning);
            if (actualFirstWarn is not null)
            {
                // diag message like
                // warning: implicit conversion from 'long long' to 'int' changes value from -4294967295 to 1 [-Wconstant-conversion]
                Assert.That(actualFirstWarn.Message, Contains.Substring("implicit conversion from ").And.Contains("changes value from -"));
            }
        }).ConfigureAwait(false);
    }
#endif
}
