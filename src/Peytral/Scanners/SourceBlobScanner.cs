using System;
using System.Collections.Generic;
using System.Threading;
using Peytral.Observations;
using Peytral.Scanners.Models;
using Peytral.Scanners.Rules;
using Peytral.Utils;

namespace Peytral.Scanners;

public class SourceBlobScanner : IAssemblyScanner
{
  public IEnumerable<RegexRule> RegexRules { get; set; } = [];
  public IEnumerable<PlainTextRule> PlainTextRules { get; set; } = [];

  public string ScannerName { get; set; } = "Source Blob Scanner";

  public IReadOnlyCollection<Observation> Scan(ScanContext context, CancellationToken token)
  {
    List<Observation> obs = [];

    var input = context.FullSourceBlob;
    var map = context.FullSourceLineMap;

    foreach (var rule in PlainTextRules)
      foreach (var match in Utilities.FindAllOffsets(input, rule.Pattern, StringComparison.OrdinalIgnoreCase))
      {
        token.ThrowIfCancellationRequested();
        obs.Add(new SourceFileObservation(ScannerName, rule.Severity, rule.Summary, rule.Description, "Source Blob", map.GetLineIndex(match)));
      }

    foreach (var rule in RegexRules)
      foreach (var match in rule.CompiledRegex.EnumerateMatches(context.FullSourceBlob))
      {
        token.ThrowIfCancellationRequested();
        obs.Add(new SourceFileObservation(ScannerName, rule.Severity, rule.Summary, rule.Description, "Source Blob", map.GetLineIndex(match.Index)));
      }

    return obs;
  }
}
