using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace Peytral.Scanners.Models.Resources;

public class ZipArchiveResource(string name, byte[] rawBytes) : ResourceContainer(name, rawBytes)
{
  protected override ICollection<ResourceDescriptor> GetSubResources()
  {
    List<ResourceDescriptor> items = [];
    using var zipFile = new ZipArchive(new MemoryStream(RawBytes), ZipArchiveMode.Read);
    foreach (var entry in zipFile.Entries)
    {
      using var reader = entry.Open();
      using var data = new MemoryStream();
      reader.CopyTo(data);
      data.Position = 0;
      var next = FromBytes(Path.GetFileNameWithoutExtension(entry.FullName), data.ToArray());
      next.LocationInfo = $"Zip archive: {Name}";
      items.Add(next);
    }

    return items;
  }
}
