using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Godot;

public static class ScannerManager
{

  static ScannerManager()
  {
    CurrentScanners = ResourceLoader.Load<ScannerPackage>(ConfigManager.CurrentConfig.DefaultScanners, null, ResourceLoader.CacheMode.IgnoreDeep);
  }

  public static ScannerPackage CurrentScanners { get; private set; }

  private static ScannerData Build<T>() where T : ScannerData, new() =>
      new T();

  private readonly static Dictionary<string, ScannerInfo> ScannerFactories = new()
  {
    {nameof(SourceTreeScannerData), new("Source Tree Scanner", Build<SourceTreeScannerData>, true, "Scanner Editor/Scanners/SourceTreeScanner")},
    {nameof(PInvokeScannerData), new("P/Invoke Scanner", Build<PInvokeScannerData>, true, "Scanner Editor/Scanners/PInvokeScanner")},
    {nameof(AssemblyReferenceScannerData), new("Assembly Reference Scanner", Build<AssemblyReferenceScannerData>, true, "Scanner Editor/Scanners/AssemblyRefScanner")},
    {nameof(MemberReferenceScannerData), new("Member Reference Scanner", Build<MemberReferenceScannerData>, true, "Scanner Editor/Scanners/MemberRefScanner")},
    {nameof(ResourceScannerData), new("Assembly Resource Scanner*", Build<ResourceScannerData>, false, "Scanner Editor/Scanners/ResourceScanner")},
  };

  public static IEnumerable<KeyValuePair<string, ScannerInfo>> EnumerateFactories() =>
    ScannerFactories.AsEnumerable();

  public static void AddScanner(string ID, ScannerInfo info) =>
    ScannerFactories[ID] = info;

  public static void ApplyUserScanners(ScannerPackage package) =>
    CurrentScanners = package;

  public static bool TryCreateScanner(string ID, [NotNullWhen(true)] out ScannerData value)
  {
    value = null;
    if (ScannerFactories.TryGetValue(ID, out var info))
    {
      value = info.Constructor();
      return true;
    }

    return false;
  }

  public static bool TryGetScannerData(string ID, out ScannerInfo value)
  {
    if (ScannerFactories.TryGetValue(ID, out var data))
    {
      value = data;
      return true;
    }

    value = new();
    return false;
  }
}
public record struct ScannerInfo(string FriendlyName, Func<ScannerData> Constructor, bool AcceptsInput, string HelpID);
