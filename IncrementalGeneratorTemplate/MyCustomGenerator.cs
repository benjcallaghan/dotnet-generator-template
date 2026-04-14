using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MyCustomNamespace;

public record struct MyData(string Name);

[Generator]
public class MyCustomGenerator : IIncrementalGenerator
{
    private const string Attribute = """
    namespace MyCustomNamespace
    {
        [global::System.AttribuateUsage(global::System.AttributeTargets.Class)]
        public class MyCustomAttribute : global::System.Attribute { }
    }
    """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(
            ctx => ctx.AddSource("MyCustomNamespace.Attributes.g.cs", Attribute)
        );

        var sourceData = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "MyCustomNamespace.MyCustomAttribute",
                static (n, ct) => true,
                static (ctx, ct) => GetDataToGenerate(ctx.SemanticModel, ctx.TargetNode, ct)
            );

        context.RegisterSourceOutput(sourceData, Execute);
    }

    private static MyData GetDataToGenerate(SemanticModel model, SyntaxNode node, CancellationToken ct)
    {
        // TODO: Transform the syntax node into a simpler data structure, which will be used to generate the source code.
        var classNode = (ClassDeclarationSyntax)node;
        return new MyData(classNode.Identifier.Text);
    }

    private static void Execute(SourceProductionContext context, MyData source)
    {
        // TODO: Transform the data into raw source code.
        string sourceCode = String.Empty;
        context.AddSource($"{source.Name}.g.cs", sourceCode);
    }
}
