using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using TestGeneratorLibrary.Models;

namespace TestGeneratorLibrary.Parsing
{
    public static class ClassParser
    {
        public static async Task<List<ParsedClassInfo>> ParseFileAsync(string filePath, string fileContent)
        {
            var tree = CSharpSyntaxTree.ParseText(fileContent);
            var root = await tree.GetRootAsync();
            var classes = new List<ParsedClassInfo>();
            var namespaceDecl = root.DescendantNodes().OfType<NamespaceDeclarationSyntax>().FirstOrDefault();
            var fileScopedNamespace = root.DescendantNodes().OfType<FileScopedNamespaceDeclarationSyntax>().FirstOrDefault();
            string namespaceName = namespaceDecl?.Name.ToString() ?? fileScopedNamespace?.Name.ToString() ?? string.Empty;
            var classDeclarations = root.DescendantNodes().OfType<ClassDeclarationSyntax>();
            foreach (var classDecl in classDeclarations)
            {
                var classInfo = ParseClass(classDecl, namespaceName);
                classes.Add(classInfo);
            }
            return classes;
        }

        private static ParsedClassInfo ParseClass(ClassDeclarationSyntax classDecl, string namespaceName)
        {
            var className = classDecl.Identifier.Text;
            var methods = new List<MethodInfo>();
            var methodDeclarations = classDecl.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(m => m.Modifiers.Any(SyntaxKind.PublicKeyword) && !m.Modifiers.Any(SyntaxKind.StaticKeyword));
            foreach (var method in methodDeclarations)
            {
                var methodInfo = new MethodInfo
                {
                    Name = method.Identifier.Text,
                    ReturnsVoid = method.ReturnType.ToString() == "void",
                    ReturnType = method.ReturnType.ToString(),
                    Parameters = method.ParameterList.Parameters.Select(p => new ParameterInfo
                    {
                        Type = p.Type.ToString(),
                        Name = p.Identifier.Text,
                        IsInterfaceByNaming = p.Type.ToString().StartsWith("I") && p.Type.ToString().Length > 1 && char.IsUpper(p.Type.ToString()[1])
                    }).ToList()
                };
                methods.Add(methodInfo);
            }
            var constructorDecl = classDecl.DescendantNodes().OfType<ConstructorDeclarationSyntax>()
                .FirstOrDefault(c => c.Modifiers.Any(SyntaxKind.PublicKeyword));
            ConstructorInfo constructorInfo = null;
            if (constructorDecl != null)
            {
                constructorInfo = new ConstructorInfo
                {
                    Parameters = constructorDecl.ParameterList.Parameters.Select(p => new ParameterInfo
                    {
                        Type = p.Type.ToString(),
                        Name = p.Identifier.Text,
                        IsInterfaceByNaming = p.Type.ToString().StartsWith("I") && p.Type.ToString().Length > 1 && char.IsUpper(p.Type.ToString()[1])
                    }).ToList()
                };
            }
            return new ParsedClassInfo
            {
                Namespace = namespaceName,
                ClassName = className,
                PublicMethods = methods,
                Constructor = constructorInfo
            };
        }
    }
}