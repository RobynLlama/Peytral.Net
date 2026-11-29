using System.IO;
using Godot;

public static class Paths
{
  public static readonly string ScannersPath = Path.Combine(OS.GetUserDataDir(), "Scanners");
  public static readonly string PacksPath = Path.Combine(OS.GetUserDataDir(), "ScannerPacks");
  public static readonly string DefaultScannerFile = Path.Combine(ScannersPath, "MyScanner.tres");
  public static readonly string DefaultPackFile = Path.Combine(PacksPath, "MyScannerPack.tres");

  static Paths()
  {
    Directory.CreateDirectory(ScannersPath);
    Directory.CreateDirectory(PacksPath);
  }
}
