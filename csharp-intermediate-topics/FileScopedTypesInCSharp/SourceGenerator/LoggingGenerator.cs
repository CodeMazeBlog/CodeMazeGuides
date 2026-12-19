using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace SourceGenerator;

[Generator]
public class LoggingGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var classes = context.SyntaxProvider.CreateSyntaxProvider(
            (syntaxNode, ct) => syntaxNode is ClassDeclarationSyntax classDeclaration
                && classDeclaration.Modifiers.Any(SyntaxKind.PartialKeyword),
            (syntaxContext, ct) => GetClassInfo((ClassDeclarationSyntax)syntaxContext.Node));

        context.RegisterSourceOutput(classes, GenerateLoggerClass);
    }

    private static (string Namespace, string ClassName) GetClassInfo(ClassDeclarationSyntax classDeclaration)
    {
        var namespaceDeclaration = classDeclaration.Ancestors()
            .OfType<BaseNamespaceDeclarationSyntax>()
            .FirstOrDefault();

        return (namespaceDeclaration?.Name.ToString() ?? "", classDeclaration.Identifier.Text);
    }

    private static void GenerateLoggerClass(SourceProductionContext sourceContext,
        (string Namespace, string ClassName) classInfo)
    {
        var (namespaceName, className) = classInfo;
        var namespaceLine = namespaceName == "" ? "" : $"namespace {namespaceName};";

        var sourceText = $$"""
            {{namespaceLine}}

            partial class {{className}}
            {
                public string Log(string message) => new {{className}}Logger().Log(message);
            }

            file class {{className}}Logger
            {
                public string Log(string message) => $"[{{className}}] {message}";
            }
            """;

        sourceContext.AddSource($"{className}Logger.g.cs", SourceText.From(sourceText, Encoding.UTF8));
    }
}
