// Copyright (c) .NET Foundation and Contributors. All Rights Reserved. Licensed under the MIT License (MIT). See License.md in the repository root for more information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using ClangSharp.Abstractions;

namespace ClangSharp.Contexts;

internal class VarDeclContextData
{
    [MemberNotNullWhen(true, nameof(TargetType), nameof(TargetTypeRemappedName))]
    [MemberNotNullWhen(false, nameof(ValueDesc))]
    public bool IsInDeclStmt => TargetType is not null;

    public ValueDesc? ValueDesc;
    public Type? TargetType { get; internal set; }
    public string? TargetTypeRemappedName { get; internal set; }
    public bool IsPointerInit { get; internal set; }
    public bool IsArrayInit { get; internal set; }
}
