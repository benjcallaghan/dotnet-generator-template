using Microsoft.CodeAnalysis;

namespace MyCustomNamespace;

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
    }
}
