using System.Threading.Tasks;
using Xunit;
using TestGeneratorLibrary.Parsing;

namespace TestGeneratorTests
{
    public class ClassParserTests
    {
        [Fact]
        public async Task ParseFileAsync_ShouldDetectClassesAndMethods()
        {
            string code = @"
using System;
namespace MyNamespace
{
    public class MyClass
    {
        public void Method1() { }
        public int Method2(string s) { return 0; }
    }
}";
            var classes = await ClassParser.ParseFileAsync("dummy.cs", code);
            Assert.Single(classes);
            var classInfo = classes[0];
            Assert.Equal("MyNamespace", classInfo.Namespace);
            Assert.Equal("MyClass", classInfo.ClassName);
            Assert.Equal(2, classInfo.PublicMethods.Count);
            Assert.Equal("Method1", classInfo.PublicMethods[0].Name);
            Assert.True(classInfo.PublicMethods[0].ReturnsVoid);
            Assert.Equal("Method2", classInfo.PublicMethods[1].Name);
            Assert.False(classInfo.PublicMethods[1].ReturnsVoid);
            Assert.Equal("string", classInfo.PublicMethods[1].Parameters[0].Type);
        }
    }
}