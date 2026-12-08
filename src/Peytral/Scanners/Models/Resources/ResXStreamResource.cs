using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Resources;

namespace Peytral.Scanners.Models.Resources;

public class ResXStreamResource(string name, byte[] rawBytes) : ResourceContainer(name, rawBytes)
{
  protected override ICollection<ResourceDescriptor> GetSubResources()
  {
    List<ResourceDescriptor> items = [];
    using ResourceReader reader = new(new MemoryStream(RawBytes));

    foreach (DictionaryEntry entry in reader)
    {
      if (entry.Key?.ToString() is { } name)
      {
        //Todo: Something with the type data
        reader.GetResourceData(name, out var type, out var data);
        var next = FromBytes(name, data);
        next.LocationInfo = $"ResX stream: {Name}";
        items.Add(next);
      }
    }

    return items;
  }
}
