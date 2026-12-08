using System.Collections.Generic;

namespace Peytral.Scanners.Models.Resources;

public abstract class ResourceContainer(string name, byte[] rawBytes) : ResourceDescriptor(name, rawBytes)
{
  protected abstract ICollection<ResourceDescriptor> GetSubResources();
  public void CollectSubResources(ICollection<ResourceDescriptor> collector)
  {
    var resources = GetSubResources();
    foreach (var item in resources)
    {
      if (item is ResourceContainer cont)
        cont.CollectSubResources(collector);

      collector.Add(item);
    }
  }
}
