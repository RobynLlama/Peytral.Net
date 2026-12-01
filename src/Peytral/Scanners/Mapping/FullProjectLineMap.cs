using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using Peytral.VirtualTree;

namespace Peytral.Scanners.Mapping;

public class FullProjectLineMap : ConcurrentDictionary<string, DocumentLineMap>
{
  public FullProjectLineMap(VTree project, string mountPoint)
  {
    foreach (var file in project.GetEnumerable(mountPoint))
      base[file.Key] = new(file.Value);
  }

  public new bool TryGetValue(string key, [NotNullWhen(true)] out DocumentLineMap? value)
  {
    value = null;
    //return from base if we already did this one
    if (base.TryGetValue(key, out var map))
    {
      value = map;
      return true;
    }

    //Not cached, doesn't exist, shut up, die
    return false;
  }
}
