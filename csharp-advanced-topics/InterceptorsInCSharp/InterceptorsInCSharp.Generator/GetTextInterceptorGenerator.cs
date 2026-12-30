using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace InterceptorsInCSharp.Generator;

[Generator]
public sealed class GetTextInterceptorGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var locations = context.SyntaxProvider
            .CreateSyntaxProvider(
                static (node, _) => node is InvocationExpressionSyntax
                {
                    Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "GetText" }
                },
                static (ctx, token) => FindLocation(ctx, token))
            .Where(static location => location is not null)
            .Collect();

        context.RegisterSourceOutput(locations, AddInterceptor);
    }

    private static InterceptableLocation? FindLocation(GeneratorSyntaxContext context, CancellationToken token)
    {
        var call = (InvocationExpressionSyntax)context.Node;
        var method = context.SemanticModel.GetSymbolInfo(call, token).Symbol;

        return method?.ContainingType.ToDisplayString() == "InterceptorsInCSharp.Example"
            ? context.SemanticModel.GetInterceptableLocation(call, token)
            : null;
    }

    private static void AddInterceptor(SourceProductionContext context, ImmutableArray<InterceptableLocation?> locations)
    {
        if (locations.IsEmpty)
            return;

        var attributes = string.Join("\n        ",
            locations.Select(location => location!.GetInterceptsLocationAttributeSyntax()));

        context.AddSource("GeneratedCode.g.cs", $$"""
            namespace System.Runtime.CompilerServices
            {
                [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
                file sealed class InterceptsLocationAttribute : Attribute
                {
                    public InterceptsLocationAttribute(int version, string data) { }
                }
            }

            namespace InterceptorsInCSharp.Generated
            {
                file static class GeneratedCode
                {
                    {{attributes}}
                    public static string InterceptorMethod(this Example example, string text)
                    {
                        return $"{text}, Code Maze!";
                    }
                }
            }
            """);
    }
}
