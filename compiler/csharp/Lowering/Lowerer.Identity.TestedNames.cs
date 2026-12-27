// The name a test gives what it tested: `truck` of `last is Truck truck`, of `last is not Truck truck`, and of
// `last.TryGetComponent(out Truck truck)`. In C# it is a variable, given what was tested as it was then:
//
//     if (last is Truck truck)
//     {
//         last = spare;
//         truck.load = 3; // of the one tested, not of `spare`
//     }
//
// As Purr it is what was tested, written again wherever the name is used (`world.Edit<Truck>(Entity<Truck>(yard.last), ...)`),
// where nothing between the test and a use can make that another entity. Otherwise it is a local of its own: made on
// the line before the `if` that tests it first,
//
//     var truck = Entity<Truck>(yard.last);
//     if (world.Has<Truck>(truck))
//
// and by the test itself anywhere else (after `&&`, in an `else if`, in a loop's test):
//
//     while (UnityKept(Entity<Truck>(yard.last), out var truck) && world.Has<Truck>(truck))

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace PurrNet.Cheetah.CSharp
{
    public sealed partial class Lowerer
    {
        // The names that are a local of their own, and what each is called
        readonly Dictionary<ISymbol, string> testedKept = new Dictionary<ISymbol, string>(SymbolEqualityComparer.Default);
        // What each name was given to, and those given to an entity as the tick started (`target.Previous() is Truck truck`)
        readonly Dictionary<ISymbol, ExpressionSyntax> testedAs = new Dictionary<ISymbol, ExpressionSyntax>(SymbolEqualityComparer.Default);
        readonly HashSet<ISymbol> testedBefore = new HashSet<ISymbol>(SymbolEqualityComparer.Default);

        // What a name given by a test stands for, where it is written again: null for a local of its own, and any other name
        ExpressionSyntax StandsFor(ISymbol name, Facts f) =>
            name == null || testedKept.ContainsKey(name) ? null : f != null && f.Given.TryGetValue(name, out var given) ? given : testedAs.TryGetValue(name, out var tested) ? tested : null;

        // Makes `named`, which the test `at` of `e` gives, a local of its own where it can't be `e` written again: what the
        // test then asks of, the local, and what goes before it in the test. `entity` is what the local is given, of the
        // type `type` where it isn't its own. Null where `named` is `e`.
        (string First, string Name)? NameKept(SyntaxNode at, ExpressionSyntax e, ILocalSymbol named, string entity, string type = null)
        {
            testedKept.TryGetValue(named, out var name);
            testedKept.Remove(named);
            testedAs[named] = e;
            if (PreviousOf(e, code))
                testedBefore.Add(named);
            bool set = IsSetIn(at, named);
            if (entity == "default" || !set && NamesTheSame(at, e, named))
                return null;
            name ??= IsLanguages(named.Name) ? Fresh(named.Name) : named.Name;
            code.Taken.Add(name);
            testedKept[named] = borrows[named] = name;
            if (ahead != null && ComesFirst(at, aheadIn))
            {
                // (a chain's guard is written twice, before the statement and in it)
                string line = (set ? "mut " : "") + (type ?? "var") + " " + name + " = " + entity + ";";
                if (!ahead.Contains(line))
                    ahead.Add(line);
                return ("", name);
            }
            return (Keeps() + (type == null ? "" : "<" + type + ">") + "(" + entity + ", out " + (set ? "mut " : "") + "var " + name + ") && ", name);
        }

        // ...the name `e.TryGetComponent(out Truck truck)` gives
        (string First, string Name)? Tried(InvocationExpressionSyntax call, ExpressionSyntax e, ArgumentSyntax given, string entity, string type = null) =>
            given.Expression is DeclarationExpressionSyntax { Designation: SingleVariableDesignationSyntax single } && model.GetDeclaredSymbol(single) is ILocalSymbol named
                ? NameKept(call, e, named, entity, type) : null;

        // `test`, with what NameKept puts before it, as one operand of what it is in
        static string KeptTest((string First, string Name)? kept, string test, bool negated, SyntaxNode at)
        {
            if (string.IsNullOrEmpty(kept?.First))
                return negated ? "!" + test : test;
            if (negated)
                return "!(" + kept.Value.First + test + ")";
            bool apart = at.Parent is BinaryExpressionSyntax b && !b.IsKind(SyntaxKind.LogicalAndExpression) && !b.IsKind(SyntaxKind.LogicalOrExpression);
            return apart ? "(" + kept.Value.First + test + ")" : kept.Value.First + test;
        }

        string Keeps() => Use("UnityKept", "// A value, named: what is asked of it and read of it is of the one it was worked out as.\nbool UnityKept<T>(T value, out T kept)\n{\n    kept = value;\n    return true;\n}\n");

        // Whether `at` is what `line`, a statement's expression or its declaration, works out first, whatever the rest of it is
        bool ComesFirst(SyntaxNode at, SyntaxNode line)
        {
            for (; at != line; at = at.Parent)
                switch (at.Parent)
                {
                    case ParenthesizedExpressionSyntax _:
                    case BinaryExpressionSyntax both when both.Left == at:
                    case PrefixUnaryExpressionSyntax not when not.IsKind(SyntaxKind.LogicalNotExpression):
                    case ConditionalExpressionSyntax choice when choice.Condition == at:
                    case AssignmentExpressionSyntax set when set.Right == at && set.IsKind(SyntaxKind.SimpleAssignmentExpression) && Calm(set.Left):
                    case EqualsValueClauseSyntax _:
                    case VariableDeclaratorSyntax _:
                    case VariableDeclarationSyntax { Variables: { Count: 1 } }:
                        break;
                    default:
                        return false;
                }
            return true;
        }

        // `other.TryGetComponent(out Truck truck);`, whose answer nothing asks for: the name is all of it
        bool OnlyNames(ExpressionSyntax e)
        {
            if (code == null || !(e is InvocationExpressionSyntax call) || !(model.GetSymbolInfo(call).Symbol is IMethodSymbol method) || ApiOf(method) != Api.TryGetComponent || SelfEntity(ReceiverOf(call), code)
                || !(call.ArgumentList.Arguments.Last().Expression is DeclarationExpressionSyntax { Designation: SingleVariableDesignationSyntax _ })
                || !(method.TypeArguments[0] is INamedTypeSymbol type) || !(IsIdentity(type) || IsSimulatedInterface(type) || IsKeptAlone(type)))
                return false;
            Expression(call);
            return true;
        }

        // Whether the member `at` is in sets `holder` (`target = null;`, `other.Target = this;`), or takes a `ref` to it
        bool IsSetIn(SyntaxNode at, ISymbol holder)
        {
            var member = at.Ancestors().OfType<MemberDeclarationSyntax>().First();
            return Writes(member).Concat(member.Under<RefExpressionSyntax>().Select(taken => taken.Expression))
                .Any(place => Same(model.GetSymbolInfo(Strip(place)).Symbol, holder));
        }

        // Whether `e` names one entity from the test `at` to each use of `named`
        bool NamesTheSame(SyntaxNode at, ExpressionSyntax e, ILocalSymbol named)
        {
            var read = new NameRead();
            if (!ReadToName(e, read, 0))
                return false;
            var member = at.Ancestors().OfType<MemberDeclarationSyntax>().First();
            // A local that a function inside the method changes, any call may
            if (!read.Reached && Writes(member).Any(place => WrittenName(place) is ISymbol written && read.Names.Contains(written) && FunctionAround(place, member) is SyntaxNode inside && !inside.Span.Contains(at.Span)))
                read.Reached = true;
            foreach (var use in member.Under<IdentifierNameSyntax>())
            {
                if (use.Identifier.ValueText != named.Name || !Same(model.GetSymbolInfo(use).Symbol, named))
                    continue;
                // (code that runs later, whenever it is called: only what nothing changes is the same then)
                if (FunctionAround(use, member) is SyntaxNode later && !later.Span.Contains(at.Span) && (read.Reached || read.Names.Any(name => IsSetIn(at, name))))
                    return false;
                int end = EndOfUse(use, at, member);
                foreach (var node in member.DescendantNodes(n => n.Span.End > at.Span.End && n.SpanStart < end))
                    if (node.SpanStart >= at.Span.End && node.Span.End <= end && !node.Span.Contains(use.Span) && ChangesRead(node, read))
                        return false;
            }
            return true;
        }

        // The function (a lambda, a local function) of `member` that `node` is in, which runs when it is called: not a
        // chain's lambda, which is a loop where it stands
        SyntaxNode FunctionAround(SyntaxNode node, SyntaxNode member) =>
            node.Ancestors().TakeWhile(a => a != member).LastOrDefault(a => a is LocalFunctionStatementSyntax
                || a is AnonymousFunctionExpressionSyntax && !(model.GetSymbolInfo(a).Symbol is IMethodSymbol lambda && IsChainLambda(lambda, model)));

        // Where what may run before a use of the name is made ends: the end of the line it is in, whose parts the
        // lowering may work out before it, or of a loop around it that the test isn't in
        static int EndOfUse(SyntaxNode use, SyntaxNode at, SyntaxNode member)
        {
            var line = use;
            while (line.Parent != null && line.Parent != member && !(line.Parent is StatementSyntax))
                line = line.Parent;
            int end = line.Span.End;
            for (var around = use.Parent; around != null && around != member; around = around.Parent)
            {
                bool loop = around is WhileStatementSyntax || around is DoStatementSyntax || around is CommonForEachStatementSyntax || around is ForStatementSyntax;
                // (a `for` that tests: what steps it runs after its body)
                if (loop && (!around.Span.Contains(at.Span) || around is ForStatementSyntax f && f.Incrementors.Any(step => step.Span.Contains(use.Span))))
                    end = Math.Max(end, around.Span.End);
            }
            return end;
        }

        // What an expression that names an entity reads to name it
        sealed class NameRead
        {
            public readonly HashSet<ISymbol> Names = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            public bool Reached;    // A call may change one: a field, a static, what is in a list
            public bool Element;    // ...an element of a list or an array, which has other names
            public bool Unknown;    // ...or it isn't known what it reads (a property's code)
        }

        // Adds what `e` reads, through the names that stand for something else. False where it is more than a name for
        // an entity: worked out twice, it does something twice, or gives another
        bool ReadToName(ExpressionSyntax e, NameRead read, int depth)
        {
            if (depth > 8 || !Calm(e))
                return false;
            foreach (var node in e.DescendantNodesAndSelf())
            {
                if (node is ElementAccessExpressionSyntax)
                    read.Reached = read.Element = true;
                if (!(node is IdentifierNameSyntax id) || !(model.GetSymbolInfo(id).Symbol is ISymbol symbol))
                    continue;
                switch (symbol)
                {
                    case ILocalSymbol _:
                    case IParameterSymbol _:
                        if (StandsFor(symbol, code) is ExpressionSyntax other)
                        {
                            if (!ReadToName(other, read, depth + 1))
                                return false;
                            break;
                        }
                        read.Names.Add(symbol);
                        // (a `ref` local, and what else is a name for a place)
                        if (symbol is ILocalSymbol { IsRef: true } || symbol is IParameterSymbol { RefKind: RefKind.Ref or RefKind.Out } || !testedKept.ContainsKey(symbol) && borrows.ContainsKey(symbol))
                            read.Reached = read.Unknown = true;
                        break;
                    case IFieldSymbol field:
                        read.Names.Add(field);
                        // (a field of a value is as steady as what has the value)
                        read.Reached |= field.IsStatic || !field.ContainingType.IsValueType;
                        break;
                    case IPropertySymbol property when IsIdentityBase(property.ContainingType) || IsUnity(property.ContainingType) && !IsAbove(property):
                        break; // `entity`, `gameObject`, `transform`, `hit.collider`: of what it is read of
                    case IPropertySymbol property:
                        read.Names.Add(property);
                        read.Reached = true;
                        read.Unknown |= !IsAutoProperty(property);
                        break;
                }
            }
            return true;
        }

        // Whether `node` itself (not what is in it) may change what is read
        bool ChangesRead(SyntaxNode node, NameRead read)
        {
            switch (node)
            {
                case AwaitExpressionSyntax _:
                case YieldStatementSyntax _:
                    return read.Reached;
                case InvocationExpressionSyntax call when read.Reached && !(model.GetSymbolInfo(call).Symbol is IMethodSymbol method && IsQuiet(method)):
                    return true;
                // A struct's own method may set its fields (`held.Take(spare)`)
                case InvocationExpressionSyntax call when ReceiverOf(call) is ExpressionSyntax on && model.GetTypeInfo(on).Type is { IsValueType: true }
                    && model.GetSymbolInfo(call).Symbol is IMethodSymbol { IsStatic: false, IsReadOnly: false } own && own.DeclaringSyntaxReferences.Length > 0:
                    return read.Unknown || WrittenName(on) is ISymbol changed && read.Names.Contains(changed);
                case AssignmentExpressionSyntax _:
                case PrefixUnaryExpressionSyntax _:
                case PostfixUnaryExpressionSyntax _:
                case ArgumentSyntax _:
                    return Writes(new[] { node }).Any(place => read.Unknown || WrittenName(place) is ISymbol written && read.Names.Contains(written)
                        || read.Element && Strip(place) is ElementAccessExpressionSyntax || read.Reached && HasCode(model.GetSymbolInfo(Strip(place)).Symbol));
                case RefExpressionSyntax taken:
                    return read.Unknown || WrittenName(taken.Expression) is ISymbol lent && read.Names.Contains(lent) || read.Element && Strip(taken.Expression) is ElementAccessExpressionSyntax;
            }
            return false;
        }
    }
}
