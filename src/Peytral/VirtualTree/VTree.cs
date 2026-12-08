using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Peytral.VirtualTree;

public class VTree
{

  private readonly ConcurrentDictionary<string, string> backingCollection = [];
  public StreamWriter GetWriterByPath(string path) =>
    new(new TreeMemoryStream(path, this));

  public VTree() { }
  public VTree(IEnumerable<KeyValuePair<string, string>> data)
  {
    backingCollection = new ConcurrentDictionary<string, string>(data);
  }

  public IEnumerable<KeyValuePair<string, string>> GetEnumerable(string? mountPoint = null)
  {
    if (string.IsNullOrEmpty(mountPoint))
      foreach (var item in backingCollection)
        yield return item;
    else
      foreach (var item in backingCollection)
        yield return new(Path.Combine(mountPoint, item.Key), item.Value);
  }

  public string this[string key]
  {
    set
    {
      backingCollection[key] = value;
    }
  }

  public void Serialize(Stream stream)
  {
    BinaryWriter writer = new(stream);
    //write item count
    writer.Write(backingCollection.Keys.Count);

    foreach ((string key, string item) in backingCollection)
    {
      writer.Write(key);
      writer.Write(item);
    }
  }

  public static bool TryDeserialize(Stream stream, [NotNullWhen(true)] out VTree? result)
  {
    BinaryReader reader = new(stream);

    try
    {
      List<KeyValuePair<string, string>> data = [];
      var items = reader.ReadInt32();
      for (int i = 0; i < items; i++)
      {
        var key = reader.ReadString();
        var value = reader.ReadString();
        data.Add(new(key, value));
      }

      result = new(data);
      return true;
    }
    catch (Exception)
    {
      //this is how we tell the caller we failed to deserialize
      //maybe do this better someday, dunno
      result = null;
      return false;
    }

  }
}
