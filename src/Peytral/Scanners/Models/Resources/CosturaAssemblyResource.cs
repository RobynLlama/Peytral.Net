using System.IO;
using System.IO.Compression;
using Mono.Cecil;

namespace Peytral.Scanners.Models.Resources;

public class CosturaAssemblyResource(string name, byte[] rawBytes) : AssemblyResource(name, rawBytes)
{
  public static CosturaAssemblyResource CreateFromMonoResource(EmbeddedResource emb)
  {
    var logicalName = emb.Name[(emb.Name.IndexOf('.') + 1)..^11];
    var stream = emb.GetResourceStream();
    using DeflateStream gunzip = new(stream, CompressionMode.Decompress);
    using MemoryStream data = new();
    gunzip.CopyTo(data);
    data.Position = 0;
    return new(logicalName, data.ToArray());
  }
}
