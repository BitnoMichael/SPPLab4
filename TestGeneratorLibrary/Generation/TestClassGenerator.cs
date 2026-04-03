using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TestGeneratorLibrary.Models;

namespace TestGeneratorLibrary.Generation
{
    public static class TestClassGenerator
    {
        public static string GenerateTestCode(ParsedClassInfo classInfo, bool smart)
        {
            var sb = new StringBuilder();
            sb.AppendLine("using System;");
            sb.AppendLine("using NUnit.Framework;");
            if (smart && HasInterfaceDependencies(classInfo.Constructor))
            {
                sb.AppendLine("using Moq;");
            }
            if (!string.IsNullOrEmpty(classInfo.Namespace))
            {
                sb.AppendLine($"using {classInfo.Namespace};");
            }
            sb.AppendLine();
            string testNamespace = string.IsNullOrEmpty(classInfo.Namespace) ? "Tests" : $"{classInfo.Namespace}.Tests";
            sb.AppendLine($"namespace {testNamespace}");
            sb.AppendLine("{");
            sb.AppendLine($"    [TestFixture]");
            sb.AppendLine($"    public class {classInfo.ClassName}Tests");
            sb.AppendLine("    {");
            if (smart)
            {
                GenerateSmartFields(sb, classInfo);
                GenerateSetUpMethod(sb, classInfo);
            }
            var methodsGrouped = classInfo.PublicMethods.GroupBy(m => m.Name);
            foreach (var group in methodsGrouped)
            {
                int overloadCount = group.Count();
                if (overloadCount == 1)
                {
                    var method = group.First();
                    GenerateTestMethod(sb, method, classInfo, smart, string.Empty);
                }
                else
                {
                    int idx = 1;
                    foreach (var method in group)
                    {
                        string suffix = $"_{string.Join("_", method.Parameters.Select(p => SanitizeTypeName(p.Type)))}";
                        GenerateTestMethod(sb, method, classInfo, smart, suffix);
                        idx++;
                    }
                }
            }
            sb.AppendLine("    }");
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static string SanitizeTypeName(string typeName)
        {
            return typeName.Replace("System.", "").Replace(".", "_").Replace("<", "_").Replace(">", "_");
        }

        private static bool HasInterfaceDependencies(ConstructorInfo constructor)
        {
            return constructor != null && constructor.Parameters.Any(p => p.IsInterfaceByNaming);
        }

        private static void GenerateSmartFields(StringBuilder sb, ParsedClassInfo classInfo)
        {
            sb.AppendLine($"        private {classInfo.ClassName} _{char.ToLower(classInfo.ClassName[0]) + classInfo.ClassName.Substring(1)}UnderTest;");
            if (classInfo.Constructor != null)
            {
                foreach (var param in classInfo.Constructor.Parameters.Where(p => p.IsInterfaceByNaming))
                {
                    string fieldName = $"_{char.ToLower(param.Name[0]) + param.Name.Substring(1)}";
                    sb.AppendLine($"        private Mock<{param.Type}> {fieldName};");
                }
            }
            sb.AppendLine();
        }

        private static void GenerateSetUpMethod(StringBuilder sb, ParsedClassInfo classInfo)
        {
            sb.AppendLine("        [SetUp]");
            sb.AppendLine("        public void SetUp()");
            sb.AppendLine("        {");
            if (classInfo.Constructor != null && classInfo.Constructor.Parameters.Count > 0)
            {
                foreach (var param in classInfo.Constructor.Parameters)
                {
                    if (param.IsInterfaceByNaming)
                    {
                        string fieldName = $"_{char.ToLower(param.Name[0]) + param.Name.Substring(1)}";
                        sb.AppendLine($"            {fieldName} = new Mock<{param.Type}>();");
                    }
                }
                var args = classInfo.Constructor.Parameters.Select(p =>
                {
                    if (p.IsInterfaceByNaming)
                        return $"_{char.ToLower(p.Name[0]) + p.Name.Substring(1)}.Object";
                    else
                        return $"default({p.Type})";
                });
                sb.AppendLine($"            _{char.ToLower(classInfo.ClassName[0]) + classInfo.ClassName.Substring(1)}UnderTest = new {classInfo.ClassName}({string.Join(", ", args)});");
            }
            else
            {
                sb.AppendLine($"            _{char.ToLower(classInfo.ClassName[0]) + classInfo.ClassName.Substring(1)}UnderTest = new {classInfo.ClassName}();");
            }
            sb.AppendLine("        }");
            sb.AppendLine();
        }

        private static void GenerateTestMethod(StringBuilder sb, MethodInfo method, ParsedClassInfo classInfo, bool smart, string nameSuffix)
        {
            string testMethodName = $"{method.Name}Test{nameSuffix}";
            sb.AppendLine("        [Test]");
            sb.AppendLine($"        public void {testMethodName}()");
            sb.AppendLine("        {");
            if (!smart)
            {
                sb.AppendLine("            Assert.Fail(\"autogenerated\");");
            }
            else
            {
                string instanceVar = $"_{char.ToLower(classInfo.ClassName[0]) + classInfo.ClassName.Substring(1)}UnderTest";
                if (method.Parameters.Count > 0)
                {
                    sb.AppendLine("            // Arrange");
                    foreach (var param in method.Parameters)
                    {
                        string defaultValue = GetDefaultValue(param.Type);
                        sb.AppendLine($"            {param.Type} {param.Name} = {defaultValue};");
                    }
                }
                sb.AppendLine("            // Act");
                string call;
                if (method.ReturnsVoid)
                {
                    call = $"{instanceVar}.{method.Name}({string.Join(", ", method.Parameters.Select(p => p.Name))});";
                    sb.AppendLine($"            {call}");
                    sb.AppendLine();
                    sb.AppendLine("            // Assert");
                    sb.AppendLine("            Assert.Fail(\"autogenerated\");");
                }
                else
                {
                    call = $"{method.ReturnType} actual = {instanceVar}.{method.Name}({string.Join(", ", method.Parameters.Select(p => p.Name))});";
                    sb.AppendLine($"            {call}");
                    sb.AppendLine();
                    sb.AppendLine("            // Assert");
                    sb.AppendLine($"            {method.ReturnType} expected = default({method.ReturnType});");
                    sb.AppendLine($"            Assert.That(actual, Is.EqualTo(expected));");
                    sb.AppendLine("            Assert.Fail(\"autogenerated\");");
                }
            }
            sb.AppendLine("        }");
            sb.AppendLine();
        }

        private static string GetDefaultValue(string type)
        {
            if (type == "int" || type == "Int32") return "0";
            if (type == "double" || type == "Double") return "0.0";
            if (type == "bool" || type == "Boolean") return "false";
            if (type == "string" || type == "String") return "null";
            if (type == "char" || type == "Char") return "'\\0'";
            if (type == "decimal" || type == "Decimal") return "0m";
            if (type == "float" || type == "Single") return "0f";
            return "null";
        }
    }
}