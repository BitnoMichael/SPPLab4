using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using TestGeneratorLibrary.Models;
using TestGeneratorLibrary.Pipeline;

namespace TestGeneratorConsole
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var options = ParseArguments(args);
            if (options == null)
            {
                Console.WriteLine("Usage: TestGeneratorConsole --inputFiles <file1.cs> <file2.cs> ... --outputDir <dir> --maxLoad <n> --maxGenerate <n> --maxWrite <n> [--smart true/false]");
                return;
            }
            var processor = new PipelineProcessor();
            await processor.ProcessAsync(options);
            Console.WriteLine("Generation completed.");
        }

        private static TestGeneratorOptions ParseArguments(string[] args)
        {
            var inputFiles = new List<string>();
            string outputDir = null;
            int maxLoad = 2;
            int maxGenerate = 2;
            int maxWrite = 2;
            bool smart = false;
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--inputFiles":
                        while (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
                        {
                            inputFiles.Add(args[++i]);
                        }
                        break;
                    case "--outputDir":
                        outputDir = args[++i];
                        break;
                    case "--maxLoad":
                        maxLoad = int.Parse(args[++i]);
                        break;
                    case "--maxGenerate":
                        maxGenerate = int.Parse(args[++i]);
                        break;
                    case "--maxWrite":
                        maxWrite = int.Parse(args[++i]);
                        break;
                    case "--smart":
                        smart = bool.Parse(args[++i]);
                        break;
                }
            }
            if (inputFiles.Count == 0 || string.IsNullOrEmpty(outputDir))
                return null;
            return new TestGeneratorOptions
            {
                InputFiles = inputFiles,
                OutputDirectory = outputDir,
                MaxConcurrentLoad = maxLoad,
                MaxConcurrentGenerate = maxGenerate,
                MaxConcurrentWrite = maxWrite,
                SmartGeneration = smart
            };
        }
    }
}