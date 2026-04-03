using System.Collections.Generic;

namespace TestGeneratorLibrary.Models
{
    public class TestGeneratorOptions
    {
        public IReadOnlyList<string> InputFiles { get; set; }
        public string OutputDirectory { get; set; }
        public int MaxConcurrentLoad { get; set; }
        public int MaxConcurrentGenerate { get; set; }
        public int MaxConcurrentWrite { get; set; }
        public bool SmartGeneration { get; set; }
    }
}