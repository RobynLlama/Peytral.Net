using System;
using System.IO;

namespace Peytral.Scanners.Models.Resources;

public class AssemblyResource(string name, byte[] rawBytes) : ResourceDescriptor(name, rawBytes)
{
  public ScanContext? CreateContextForAssembly()
  {
    try
    {
      return new ScanContext(new MemoryStream(RawBytes), Name);
    }
    catch (BadImageFormatException)
    {
      return null;
    }

  }
}
