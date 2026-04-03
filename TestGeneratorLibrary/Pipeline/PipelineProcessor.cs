using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using TestGeneratorLibrary.Models;
using TestGeneratorLibrary.Parsing;
using TestGeneratorLibrary.Generation;

namespace TestGeneratorLibrary.Pipeline
{
    public class PipelineProcessor
    {
        public async Task ProcessAsync(TestGeneratorOptions options)
        {
            var loadBlock = new TransformBlock<string, (string filePath, string content)>(
                async filePath =>
                {
                    string content = await File.ReadAllTextAsync(filePath);
                    return (filePath, content);
                },
                new ExecutionDataflowBlockOptions { MaxDegreeOfParallelism = options.MaxConcurrentLoad }
            );
            var generateBlock = new TransformManyBlock<(string filePath, string content), (string relativePath, string testCode)>(
                async input =>
                {
                    var classes = await ClassParser.ParseFileAsync(input.filePath, input.content);
                    var results = new List<(string, string)>();
                    foreach (var classInfo in classes)
                    {
                        string testCode = TestClassGenerator.GenerateTestCode(classInfo, options.SmartGeneration);
                        string outputFileName = $"{classInfo.ClassName}Tests.cs";
                        string relativePath = Path.Combine(options.OutputDirectory, outputFileName);
                        results.Add((relativePath, testCode));
                    }
                    return results;
                },
                new ExecutionDataflowBlockOptions { MaxDegreeOfParallelism = options.MaxConcurrentGenerate }
            );
            var writeBlock = new ActionBlock<(string filePath, string testCode)>(
                async item =>
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(item.filePath));
                    await File.WriteAllTextAsync(item.filePath, item.testCode);
                },
                new ExecutionDataflowBlockOptions { MaxDegreeOfParallelism = options.MaxConcurrentWrite }
            );
            loadBlock.LinkTo(generateBlock, new DataflowLinkOptions { PropagateCompletion = true });
            generateBlock.LinkTo(writeBlock, new DataflowLinkOptions { PropagateCompletion = true });
            foreach (var file in options.InputFiles)
            {
                await loadBlock.SendAsync(file);
            }
            loadBlock.Complete();
            await writeBlock.Completion;
        }
    }
}