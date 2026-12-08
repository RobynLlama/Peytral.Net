using System;
using Mono.Cecil;

namespace Peytral.Scanners.Models.Resources;

public class ResourceDescriptor(string name, byte[] rawBytes)
{
  public readonly string Name = name;
  public string LocationInfo = string.Empty;
  public readonly byte[] RawBytes = rawBytes;

  public static ResourceDescriptor FromMonoResource(Resource resource)
  {
    if (resource is EmbeddedResource emb)
      return FromBytes(emb.Name, emb.GetResourceData());

    //placeholder for file and assembly links, todo!
    return FromBytes(resource.Name, []);
  }

  public static ResourceDescriptor FromBytes(string name, byte[] rawBytes)
  {
    //TODO: all checks should validate the file is actually what
    //it appears to be and default to a plain ResourceDescription
    //if it is not

    //Dlls inside resources
    if (name.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)
    || ResourceScanner.WindowsPERule.MatchesSequence(rawBytes))
      return new AssemblyResource(name, rawBytes);

    //zips inside resources
    if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)
    || ResourceScanner.ZipRule.MatchesSequence(rawBytes))
      return new ZipArchiveResource(name, rawBytes);

    //TODO: more robust detection of various compressed streams, etc

    if (name.EndsWith(".resources", StringComparison.OrdinalIgnoreCase))
      return new ResXStreamResource(name, rawBytes);

    return new ResourceDescriptor(name, rawBytes);
  }
}
