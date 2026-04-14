namespace IncrementalGeneratorTemplate;

public class Class1
{
    private const string Attribute = """
    namespace MyCustomGenerator
    {
        [global::System.AttribuateUsage(global::System.AttributeTargets.Class)]
        public class MyCustomAttribute : global::System.Attribute { }
    }
    """;
}
