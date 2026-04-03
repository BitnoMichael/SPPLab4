using System.Collections.Generic;

namespace TestGeneratorLibrary.Models
{
    public class ParsedClassInfo
    {
        public string Namespace { get; set; }
        public string ClassName { get; set; }
        public List<MethodInfo> PublicMethods { get; set; }
        public ConstructorInfo Constructor { get; set; }
    }

    public class MethodInfo
    {
        public string Name { get; set; }
        public bool ReturnsVoid { get; set; }
        public string ReturnType { get; set; }
        public List<ParameterInfo> Parameters { get; set; }
    }

    public class ParameterInfo
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public bool IsInterfaceByNaming { get; set; }
    }

    public class ConstructorInfo
    {
        public List<ParameterInfo> Parameters { get; set; }
    }
}