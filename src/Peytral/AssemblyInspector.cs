using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Peytral.Observations;
using Peytral.Scanners;
using Peytral.Scanners.Models;

namespace Peytral;

public static class AssemblyInspector
{
  public static bool CacheEnabled { get; private set; } = false;
  public static string CacheDirectory { get; private set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Peytral.Net", ".cache");
  public static void SetCacheOptions(bool enabled, string location = "")
  {
    if (enabled == false)
    {
      CacheEnabled = false;
      return;
    }

    DirectoryInfo dir = new(location);
    CacheDirectory = dir.FullName;
    if (dir.Exists)
    {
      CacheEnabled = enabled;
      return;
    }

    try
    {
      dir.Create();
      CacheEnabled = enabled;
    }
    catch (Exception)
    {
      //report issue maybe?
    }
    finally
    {
      CacheEnabled = false;
    }
  }
  private static async Task<ScanResult> ScanAssemblyAsync(ScanContext ctx, IEnumerable<IAssemblyScanner> scanners, CancellationToken cancellationToken = default)
  {
    //Create tasks
    Task<IReadOnlyCollection<Observation>>[] tasks = scanners
      .Select(scanner => Task.Run(() =>
        {
          cancellationToken.ThrowIfCancellationRequested();
          var results = scanner.Scan(ctx);

          return results;
        }, cancellationToken)).ToArray();
    //Ignore the range selector hint above for readability

    //results
    IReadOnlyList<Observation> observations = [.. (await Task.WhenAll(tasks)).SelectMany(obs => obs)];

    ScanResult results = new(ctx, observations);

    return results;
  }

  public static async Task<IEnumerable<ScanResult>> ScanAssembliesAsync(IEnumerable<ScanContext> contexts, IEnumerable<IAssemblyScanner> scanners)
  {
    List<Task<ScanResult>> scans = [];
    List<ScanContext> discoveredCtxs = [];

    foreach (var item in contexts)
      item.CollectContextsFromResources(discoveredCtxs);

    ScanContext[] allCtx = [.. contexts, .. discoveredCtxs];

    foreach (ScanContext item in allCtx)
      scans.Add(ScanAssemblyAsync(item, scanners));

    await Task.WhenAll(scans);
    return scans.Select(x => x.GetAwaiter().GetResult());
  }
}
