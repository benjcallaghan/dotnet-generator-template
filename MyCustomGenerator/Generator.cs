using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace MyCustomGenerator;

public record struct MyData(string Name);

[Generator]
public class Generator : IIncrementalGenerator
{
    private const string Attribute = """
        namespace MyCustomGenerator
        {
            [global::Microsoft.CodeAnalysis.Embedded]
            [global::System.AttribuateUsage(global::System.AttributeTargets.Class)]
            internal class MyCustomAttribute : global::System.Attribute { }
        }
        """;

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(ctx =>
        {
            ctx.AddEmbeddedAttributeDefinition();
            ctx.AddSource("MyCustomGenerator.Attributes.g.cs", Attribute);
        });

        var sourceData = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                "MyCustomGenerator.MyCustomAttribute",
                static (n, ct) => true, // Assuming that the attribute is only applied to valid targets.
                GetDataToGenerate
            );

        context.RegisterSourceOutput(sourceData, Execute);
    }

    private static MyData GetDataToGenerate(GeneratorAttributeSyntaxContext context, CancellationToken ct)
    {
        // TODO: Transform the syntax node into a simpler data structure, which will be used to generate the source code.
        var classNode = (ClassDeclarationSyntax)context.TargetNode;
        return new MyData(classNode.Identifier.Text);
    }

    private static void Execute(SourceProductionContext context, MyData source)
    {
        // TODO: Transform the data into raw source code.
        string sourceCode = String.Empty;
        context.AddSource($"{source.Name}.g.cs", sourceCode);
    }
}
