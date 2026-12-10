using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Peytral.Observations;
using Peytral.Scanners.Models;
using Peytral.Scanners.Rules;

namespace Peytral.Scanners;

public class AssemblyReferencesScanner : SimpleScannerBase
{
  public IEnumerable<RegexRule> RegexRules { get; set; } = [];
  public IEnumerable<PlainTextRule> PlainTextRules { get; set; } = [];

  public AssemblyReferencesScanner()
  {
    ScannerName = "Assembly Reference Scanner";
  }

  public override IReadOnlyCollection<Observation> Scan(ScanContext context, CancellationToken token)
  {
    //turns out every member ref is also recorded in a
    //typedef so this is safe and faster

    var data = context.Assembly.Modules
      .SelectMany(m => m.GetTypeReferences())
      .Select(t => t.Namespace)
      .Where(ns => !string.IsNullOrEmpty(ns))
      .Distinct(StringComparer.OrdinalIgnoreCase)
      .ToHashSet();

    List<Observation> obs = [];
    var location = $"{context.Assembly.Name.Name} assembly metadata";

    foreach (var item in data)
    {
      token.ThrowIfCancellationRequested();
      RunPlainTextMatches(obs, PlainTextRules, item, location, token);
      RunRegexMatches(obs, RegexRules, item, location, token);
    }

    return obs;
  }
}
