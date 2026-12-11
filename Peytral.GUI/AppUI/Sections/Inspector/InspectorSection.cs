using System.IO;
using System.IO.Compression;
using System.Linq;
using Godot;
using Peytral.Observations;

[GlobalClass]
public partial class InspectorSection : VBoxContainer
{
  [Export, ExportGroup("Buttons")]
  public Button BtnNew;
  [Export]
  public Button BtnSave;
  [Export]
  public Button BtnClose;
  [Export]
  public Button BtnConfig;
  [Export]
  public Button BtnHelp;
  [Export]
  public Button BtnSwitch;
  [Export, ExportGroup("Other")]
  public ConfigWindow Config;

  private readonly Logger.LogSink Log = new("Inspector");
  public override void _Ready()
  {
    BtnNew.Pressed += OpenDialogue;
    BtnSave.Pressed += OpenExportDialogue;
    BtnClose.Pressed += DocumentManager.CloseDocument;
    BtnConfig.Pressed += () => Config.PopupCentered();
    BtnHelp.Pressed += () => HelpDialog.Instance.PopupCentered();
  }

  private void OpenDialogue() =>
    DialogManager.RequestFile(AssemblySelected, ["*.dll, *.zip"], System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments));

  private void OpenExportDialogue() =>
    DialogManager.RequestSaveFile(SaveReport, ["*.zip"], Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), "results.zip"));

  private async void AssemblySelected(string path)
  {
    using var busy = WorkingPanel.Instance.GetBusyLock();
    var ext = Path.GetExtension(path).ToLowerInvariant();
    switch (ext)
    {
      case ".dll":
        await DocumentManager.ScanSingleFile(path);
        break;
      case ".zip":
        await DocumentManager.ScanZipArchive(path);
        break;
      default:
        Log.LogMessage($"Unable to service file file from path: {path}");
        break;
    }
  }

  private void SaveReport(string path)
  {
    using var working = WorkingPanel.Instance.GetBusyLock();
    using ZipArchive zip = new(new FileStream(path, FileMode.Create, System.IO.FileAccess.ReadWrite), ZipArchiveMode.Create);

    if (DocumentManager.LastScanResults is null)
    {
      Log.LogError("Last Scan Results is null in export, did you forget to scan something?");
      return;
    }

    var discriminator = 0;

    foreach (var result in DocumentManager.LastScanResults)
    {

      var prefix = $"{result.Context.Assembly.Name.Name}.{discriminator++}";

      if (ConfigManager.CurrentConfig.ExportIncludesFileTrees)
      {
        foreach (var item in result.Context.VirtualProject.GetEnumerable())
        {
          using var writer = new StreamWriter(zip.CreateEntry(Path.Combine(prefix, "project", item.Key)).Open());
          writer.Write(item.Value);
        }
      }

      if (ConfigManager.CurrentConfig.ExportIncludesResources)
      {
        foreach (var item in result.Context.Resources)
        {
          using var writer = zip.CreateEntry(Path.Combine(prefix, "resources", item.Name)).Open();
          writer.Write(item.RawBytes);
        }
      }

      if (ConfigManager.CurrentConfig.ExportIncludesObservations)
      {
        using var obsWriter = new StreamWriter(zip.CreateEntry(Path.Combine(prefix, "observations.txt")).Open());
        foreach (var item in result.Observations)
        {
          obsWriter.Write($"""
        {item.GetType().Name} ({item.Severity}) — {item.Summary}
        Detected By: {item.ScannerName}
        Message: {item.Description}


        """);
        }
      }

    }
  }
}
