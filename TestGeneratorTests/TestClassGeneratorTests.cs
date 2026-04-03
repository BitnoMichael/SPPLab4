using System.Collections.Generic;
using Xunit;
using TestGeneratorLibrary.Models;
using TestGeneratorLibrary.Generation;

namespace TestGeneratorTests
{
    public class TestClassGeneratorTests
    {
        [Fact]
        public void GenerateTestCode_SimpleClass_ShouldContainAssertFail()
        {
            var classInfo = new ParsedClassInfo
            {
                Namespace = "MyNamespace",
                ClassName = "MyClass",
                PublicMethods = new List<MethodInfo>
                {
                    new MethodInfo { Name = "Foo", ReturnsVoid = true, Parameters = new List<ParameterInfo>() }
                }
            };
            string code = TestClassGenerator.GenerateTestCode(classInfo, false);
            Assert.Contains("Assert.Fail", code);
            Assert.Contains("public void FooTest()", code);
        }

        [Fact]
        public void GenerateTestCode_SmartWithInterfaceDependency_ShouldGenerateMoqAndSetUp()
        {
            var classInfo = new ParsedClassInfo
            {
                Namespace = "MyNamespace",
                ClassName = "MyClass",
                Constructor = new ConstructorInfo
                {
                    Parameters = new List<ParameterInfo>
                    {
                        new ParameterInfo { Type = "IService", Name = "service", IsInterfaceByNaming = true }
                    }
                },
                PublicMethods = new List<MethodInfo>
                {
                    new MethodInfo { Name = "Bar", ReturnsVoid = false, ReturnType = "int", Parameters = new List<ParameterInfo>() }
                }
            };
            string code = TestClassGenerator.GenerateTestCode(classInfo, true);
            Assert.Contains("using Moq;", code);
            Assert.Contains("private Mock<IService> _service;", code);
            Assert.Contains("[SetUp]", code);
            Assert.Contains("_service = new Mock<IService>();", code);
            Assert.Contains("_myClassUnderTest = new MyClass(_service.Object);", code);
            Assert.Contains("int actual = _myClassUnderTest.Bar();", code);
            Assert.Contains("int expected = default(int);", code);
            Assert.Contains("Assert.That(actual, Is.EqualTo(expected));", code);
        }
    }
}