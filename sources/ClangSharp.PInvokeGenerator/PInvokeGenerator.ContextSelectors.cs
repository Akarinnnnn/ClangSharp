// Copyright (c) .NET Foundation and Contributors. All Rights Reserved. Licensed under the MIT License (MIT). See License.md in the repository root for more information.

using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace ClangSharp;

public partial class PInvokeGenerator
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="initialContextNode"></param>
    /// <returns>Target context node or <see langword="null"/> if nothing match.</returns>
    private delegate LinkedListNode<(Cursor Cursor, object? UserData)>? ContextNodeSelectorFunc(LinkedListNode<(Cursor Cursor, object? UserData)> initialContextNode);

    private static class ContextSelector
    {
        internal static ContextNodeSelectorFunc LastCursor<TCursor>()
            where TCursor : Cursor
        {
            return node => {
                while (node is { ValueRef.Cursor: not TCursor })
                {
                    var prev = node.Previous;
                    node = prev!;
                }

                return node;
            };
        }

        internal static ContextNodeSelectorFunc LastDataPresent<TCursor, TData>()
            where TCursor : Cursor where TData : notnull
        {
            return node => {
                while (node is { ValueRef: { Cursor: not TCursor, UserData: null or not TData } })
                {
                    var prev = node.Previous;
                    node = prev!;
                }

                return node;
            };
        }
    }

    /// <devdoc>
    /// <summary>
    /// Attempt to match previous contexts for a suitable mutable <see cref="Context{,}"/> wrapper.
    /// </summary>
    /// <typeparam name="TDecl"></typeparam>
    /// <typeparam name="TUserData"></typeparam>
    /// <param name="ctx">Available if returned <see langword="true"/></param>
    /// <param name="includeLast"></param>
    /// <returns>Returns <see langword="true"/> when successfully created a wrapper, otherwise <paramref name="ctx"/> contains invalid value.</returns>
    /// </devdoc>
    private bool TryMatchPrevDeclContext<TDecl, TUserData>([MaybeNullWhen(false)] out Context<TDecl, TUserData> ctx, bool includeLast = false)
        where TDecl : Decl where TUserData : notnull
    {
        return TryMatchMutableContext(out ctx, previousContext => {
            if (!includeLast)
            {
                previousContext = previousContext.Previous!;
                if (previousContext is null)
                {
                    return null;
                }
            }

            while (previousContext.Value.Cursor is not Decl)
            {
                var previous = previousContext.Previous;
                if (previous is null)
                {
                    return null;
                }

                previousContext = previous;
            }

            return previousContext;
        });
    }

    /// <devdoc>
    /// <summary>
    /// Attempt to match previous contexts for a suitable mutable <see cref="Context{TStmt, TUserData}"/> wrapper.
    /// </summary>
    /// <typeparam name="TStmt"></typeparam>
    /// <typeparam name="TUserData"></typeparam>
    /// <param name="ctx">Available if returned <see langword="true"/></param>
    /// <param name="preserveParen"></param>
    /// <param name="preserveImplicitCast"></param>
    /// <returns>Returns <see langword="true"/> when successfully created a wrapper, otherwise <paramref name="ctx"/> contains invalid value.</returns>
    /// </devdoc>
    private bool TryMatchPrevStmtContext<TStmt, TUserData>([MaybeNullWhen(false)] out Context<TStmt, TUserData> ctx, bool preserveParen = false, bool preserveImplicitCast = false)
        where TStmt : Stmt where TUserData : notnull
    {
        return TryMatchMutableContext(out ctx, previousContext => {
            do
            {
                previousContext = previousContext.Previous!;
            }
            while (previousContext is not null && (
                    (!preserveParen && (previousContext.ValueRef.Cursor is ParenExpr))
                    || (!preserveImplicitCast && (previousContext.ValueRef.Cursor is ImplicitCastExpr))
                ));

            return previousContext;
        });
    }


    /// <devdoc>
    /// <summary>
    /// Attempt to match previous contexts for suitable mutable <see cref="Context{,}"/> wrapper.
    /// </summary>
    /// <typeparam name="TCursor">Desired cursor type</typeparam>
    /// <typeparam name="TUserData">Desired user data type</typeparam>
    /// <param name="ctx">Available if returned <see langword="true"/></param>
    /// <param name="selectContext">Pass <see langword="null"/> to match only the last context.</param>
    /// <returns>Returns <see langword="true"/> when successfully created a wrapper, otherwise <paramref name="ctx"/> contains invalid value.</returns>
    /// </devdoc>
    private bool TryMatchMutableContext<TCursor, TUserData>(
        [MaybeNullWhen(false)] out Context<TCursor, TUserData> ctx,
        ContextNodeSelectorFunc? selectContext = null)
        where TCursor : Cursor where TUserData : notnull
    {
        var lastCtxNode = _context.Last;
        Debug.Assert(lastCtxNode is not null);

        return Context<TCursor, TUserData>.MatchOnceFrom(lastCtxNode, out ctx, selectContext);
    }

    private void InitializeContextForCurrentCursor<TCursor, TData>(out Context<TCursor, TData> ctx, TData suppliedUserData)
         where TCursor : Cursor where TData : notnull
    {
        var lastCtxNode = _context.Last;
        Debug.Assert(lastCtxNode is not null);

        var prevContextIsTargetCursor = Context<TCursor, TData>.MatchOnceFrom(lastCtxNode, out ctx, selectContext: null);
        Debug.Assert(prevContextIsTargetCursor, $"Unable to initialize context user data '{typeof(TData).Name}' for cursor type '{typeof(TCursor).Name}': " +
            $"Previous context isn't owned by the desired cursor.");

        Debug.Assert(!ctx.HasValue, $"Unable to initialize context user data '{typeof(TData).Name}' for cursor type '{typeof(TCursor).Name}': " +
            $"The context is already initialized with user data with type '{ctx.TargetContextNode!.ValueRef.UserData!.GetType().Name}'. " +
            $"Note: double initialization is not supported.");

        ctx.UserData = suppliedUserData;
    }


    public (Cursor Cursor, object? UserData) PreviousContext
    {
        get
        {
            var previousContext = PreviousContextNode;

            return previousContext.Value;
        }
    }

    private LinkedListNode<(Cursor Cursor, object? UserData)> PreviousContextNode
    {
        get
        {
            var previousContext = _context.Last;
            Debug.Assert(previousContext is not null);

            previousContext = previousContext.Previous;
            Debug.Assert(previousContext is not null);
            return previousContext;
        }
    }

    public (Cursor Cursor, object? UserData) CurrentContext
    {
        get
        {
            var currentContext = _context.Last;
            Debug.Assert(currentContext is not null);
            return currentContext.Value;
        }
    }

    private UncheckedStmtContextScope.Enumerator EnumerateUncheckedScope() => new(_uncheckedContext);
}
