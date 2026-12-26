// A call of an extension method of the game's, read as the call of the static method it is:
//
//     ship.Heal(2);    scores.Fill(3);    place.Move(1);         (the last takes `this ref Place`)
//     Tools.Heal(ship, 2);    Tools.Fill(scores, 3);    Tools.Move(ref place, 1);
//
// So what the method changes or reads of the object it is called on is found as any other argument's is: another
// entity's component is lent by an Edit, the code's own is itself, a list or an object of the game's own class is the
// place it is kept at. `ship?.Heal(2);` of an identity, a statement, is its test for null and the call.

using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace PurrNet.Cheetah.CSharp
{
    public sealed partial class Lowerer
    {
        static SentMessages ExtensionsAsCalls(Reading reading)
        {
            var (compilation, cancel) = (reading.Compilation, reading.Cancel);
            var names = new HashSet<string>(compilation.SyntaxTrees.Where(tree => !IsShownTree(tree) && MayHave(tree, "this")).SelectMany(tree => tree.Declared<MethodDeclarationSyntax>())
                .Where(d => d.ParameterList.Parameters.Count > 0 && d.ParameterList.Parameters[0].Modifiers.Any(SyntaxKind.ThisKeyword)).Select(d => d.Identifier.ValueText));
            if (names.Count == 0)
                return null;
            var rewrites = new Dictionary<SyntaxTree, List<Rewrite>>();
            var planner = reading.Planner();
            foreach (var tree in compilation.SyntaxTrees)
            {
                cancel.ThrowIfCancellationRequested();
                if (IsShownTree(tree) || !MayHaveAny(tree, names))
                    continue;
                var m = planner.ModelOf(tree);
                // (In the file's order, so of `a.One().Two()` the outer call's start is written first)
                foreach (var call in tree.All<InvocationExpressionSyntax>())
                {
                    var name = (call.Expression as MemberAccessExpressionSyntax)?.Name ?? (call.Expression as MemberBindingExpressionSyntax)?.Name;
                    if (name == null || !names.Contains(name.Identifier.ValueText) || !(m.GetSymbolInfo(call).Symbol is IMethodSymbol { ReducedFrom: IMethodSymbol method })
                        || method.DeclaringSyntaxReferences.Length == 0 || IsGenerated(method) || !planner.SimulationMay(call))
                        continue;
                    string called = method.ContainingType.ToMinimalDisplayString((SemanticModel)m, call.SpanStart) + ".";
                    string passed = method.Parameters[0].RefKind == RefKind.Ref ? "ref " : "";
                    string next = call.ArgumentList.Arguments.Count > 0 ? ", " : "";
                    var open = call.ArgumentList.OpenParenToken;
                    if (call.Expression is MemberAccessExpressionSyntax on)
                    {
                        var between = TextSpan.FromBounds(on.Expression.Span.End, open.Span.End);
                        if (on.DescendantTrivia(between).Any(t => t.IsDirective))
                            continue;
                        Add(rewrites, tree, new Rewrite(new TextSpan(call.SpanStart, 0), called).Copy(name.Span).Write("(" + passed));
                        Add(rewrites, tree, new Rewrite(between, next));
                    }
                    else if (call.Parent is ConditionalAccessExpressionSyntax { Parent: ExpressionStatementSyntax line } maybe && IsIdentity(m.GetTypeInfo(maybe.Expression).Type) && IsNamed(maybe.Expression))
                    {
                        // (A place named twice is the same place: a name, or a field of one)
                        Add(rewrites, tree, new Rewrite(TextSpan.FromBounds(line.SpanStart, open.Span.End), "{ if (").Copy(maybe.Expression.Span).Write(" != null) " + called).Copy(name.Span).Write("(")
                            .Copy(maybe.Expression.Span).Write(next));
                        Add(rewrites, tree, new Rewrite(new TextSpan(line.Span.End, 0), " }"));
                    }
                }
            }
            return Rewritten(compilation, rewrites, cancel);
        }

        static bool IsNamed(ExpressionSyntax e) =>
            e is IdentifierNameSyntax || e is ThisExpressionSyntax || e is MemberAccessExpressionSyntax access && IsNamed(access.Expression);
    }
}
