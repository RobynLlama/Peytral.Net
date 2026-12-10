using System;
using System.Collections.Generic;
using System.Threading;
using Peytral.Observations;
using Peytral.Scanners.Models;
using Peytral.Scanners.Rules;
using Peytral.Utils;

namespace Peytral.Scanners;

/// <summary>
/// A simple base scanner for scanners that do not have a location
/// to report. EG assembly meta scanners, reference scanners, etc
/// </summary>
public abstract class SimpleScannerBase : IAssemblyScanner
{
  public string ScannerName { get; set; } = "Name not set";
  public abstract IReadOnlyCollection<Observation> Scan(ScanContext context, CancellationToken token);

  protected void RunPlainTextMatches(ICollection<Observation> obs, IEnumerable<PlainTextRule> rules, string input, string Location, CancellationToken token = default)
  {
    foreach (var rule in rules)
      foreach (var _ in Utilities.FindAllOffsets(input, rule.Pattern, StringComparison.OrdinalIgnoreCase))
      {
        token.ThrowIfCancellationRequested();
        obs.Add(new Observation(ScannerName, rule.Severity, rule.Summary, rule.Description, Location));
      }

  }

  protected void RunRegexMatches(ICollection<Observation> obs, IEnumerable<RegexRule> rules, string input, string Location, CancellationToken token = default)
  {
    foreach (var rule in rules)
      foreach (var _ in rule.CompiledRegex.EnumerateMatches(input))
      {
        token.ThrowIfCancellationRequested();
        obs.Add(new Observation(ScannerName, rule.Severity, rule.Summary, rule.Description, Location));
      }

  }
}
