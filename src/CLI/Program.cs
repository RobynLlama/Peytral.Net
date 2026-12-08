using System;
using System.IO;
using Peytral;
using Peytral.Scanners;
using Peytral.Scanners.Models;

if (args.Length == 0)
{
  Console.WriteLine("Usage: Peytral <assembly path>");
  Environment.ExitCode = -1;
  return;
}

string assemblyPathRaw = args[0];
string assemblyPath = Path.Combine(Environment.CurrentDirectory, assemblyPathRaw);

var ctx = new ScanContext(assemblyPath);
var cacheDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Peytral.CLI", "cache");

Console.WriteLine($"Cache directory: {cacheDir}");
AssemblyInspector.SetCacheOptions(false, cacheDir);

IAssemblyScanner[] scanners = [
  new SourceTreeScanner()
  {
    RegexRules = [
      new(@"using.*;", "Example Regex Rule", "Using statement detected", Peytral.Observations.SeverityLevel.Message)
    ],
    PlainTextRules = [
      new(@"System.", "Example Plaintext Rule", "System.* detected", Peytral.Observations.SeverityLevel.Message)
    ],
  },
  new MemberReferenceScanner()
  {
    PlainTextRules = DemoLists.MemberRefPlainTextRules,
  },
  new PInvokeScanner()
  {
    PlainTextRules = DemoLists.PInvokePlainTextRules,
  },
  new AssemblyReferencesScanner()
  {
    PlainTextRules = DemoLists.AssemblyReferencePlainTextRules,
  },
  //new ResourceScanner(),
];

var results = await AssemblyInspector.ScanAssembliesAsync([ctx], scanners);
var disc = 0;
foreach (var item in results)
{
  Console.WriteLine($"Result: {item.Context.FullName} files:");
  foreach (var thing in item.Context.VirtualProject.GetEnumerable($"{Path.GetFileNameWithoutExtension(item.Context.FullName)}.{disc++}"))
  {
    Console.WriteLine($"  {thing.Key}");
  }
  Console.WriteLine($"Observations: ");
  foreach (var obs in item.Observations)
  {
    Console.WriteLine(obs);
  }
}
