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
  private static ScanResult ScanAssembly(ScanContext ctx, IEnumerable<IAssemblyScanner> scanners, CancellationToken token = default)
  {
    List<Observation> observations = [];

    foreach (var scanner in scanners)
    {
      token.ThrowIfCancellationRequested();
      observations.AddRange(scanner.Scan(ctx, token));
    }

    return new ScanResult(ctx, observations);
  }

  public static IEnumerable<ScanResult> ScanAssemblies(IEnumerable<ScanContext> contexts, IEnumerable<IAssemblyScanner> scanners, CancellationToken token = default)
  {
    List<ScanResult> results = [];
    List<ScanContext> allCtxs = [.. contexts];

    //discover resources that also need scanning
    foreach (var item in contexts)
    {
      token.ThrowIfCancellationRequested();
      allCtxs.AddRange(item.CollectContextsFromResources(token));
    }

    //enumerating an IEnumerable is not thread-safe
    //so make it a concrete array here
    IAssemblyScanner[] scannerList = [.. scanners];

    //use parallel processing here for CPU bound work
    //async was a mistake woops
    return allCtxs
      .AsParallel()
      .WithCancellation(token)
      .Select(ctx => ScanAssembly(ctx, scannerList, token))
      .ToArray();
  }
}
