// Solution to exercise 5 of csharp/20-reflection-and-source-generators.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Gen;

[Generator]
public sealed class ToStringGenerator : IIncrementalGenerator
{
    private const string AttributeSource = """
        namespace Gen
        {
            [System.AttributeUsage(System.AttributeTargets.Class)]
            internal sealed class AutoToStringAttribute : System.Attribute { }
        }
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx => ctx.AddSource("AutoToStringAttribute.g.cs", SourceText.From(AttributeSource, Encoding.UTF8)));

        var classes = context.SyntaxProvider.ForAttributeWithMetadataName(
            "Gen.AutoToStringAttribute",
            predicate: static (node, _) => node is ClassDeclarationSyntax,
            transform: static (ctx, _) =>
            {
                var symbol = (INamedTypeSymbol)ctx.TargetSymbol;
                var props = symbol.GetMembers().OfType<IPropertySymbol>()
                    .Where(p => p.DeclaredAccessibility == Accessibility.Public && !p.IsStatic && p.GetMethod is not null)
                    .Select(p => p.Name).ToImmutableArray();
                return (Ns: symbol.ContainingNamespace.IsGlobalNamespace ? null : symbol.ContainingNamespace.ToDisplayString(),
                        Name: symbol.Name, Props: props);
            });

        context.RegisterSourceOutput(classes, static (spc, c) =>
        {
            var sb = new StringBuilder();
            if (c.Ns is not null) sb.AppendLine($"namespace {c.Ns} {{");
            sb.AppendLine($"partial class {c.Name}");
            sb.AppendLine("{");
            sb.AppendLine("    public override string ToString() => $\"" + c.Name + " {{ " + string.Join(", ", c.Props.Select(p => $"{p} = {{{p}}}")) + " }}\";");
            sb.AppendLine("}");
            if (c.Ns is not null) sb.AppendLine("}");
            spc.AddSource($"{c.Name}.ToString.g.cs", SourceText.From(sb.ToString(), Encoding.UTF8));
        });
    }
}
