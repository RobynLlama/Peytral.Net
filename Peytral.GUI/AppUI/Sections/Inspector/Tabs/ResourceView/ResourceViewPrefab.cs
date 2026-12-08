using System;
using System.IO;
using Godot;
using Peytral.Observations;
using Peytral.Scanners.Models;
using Peytral.Scanners.Models.Resources;

[GlobalClass]
public partial class ResourceViewPrefab : PanelContainer, IPoolItem
{

  [Export]
  public Button SaveButton;
  [Export]
  public Button ScanButton;
  [Export, ExportGroup("Text")]
  public Label LblName;
  [Export]
  public Label LblLocation;
  [Export]
  public Label LblSize;
  [Export]
  public Label LblAnalysis;

  private ResourceDescriptor CurrentResource;

  public Action<ResourceDescriptor> SaveResourceCallback;

  public override void _Ready()
  {
    SaveButton.Pressed += () => SaveResourceCallback?.Invoke(CurrentResource);
    ScanButton.Pressed += ScanThisItem;
  }

  private async void ScanThisItem()
  {
    var stream = new MemoryStream(CurrentResource.RawBytes);
    var context = new ScanContext(stream, CurrentResource.Name);
    await DocumentManager.ScanSingleFile(context);
  }

  public void DisplayResource(ResourceDescriptor resource)
  {
    CurrentResource = resource;
    LblName.Text = $"Name: {resource.Name}";
    LblLocation.Text = $"Location: {resource.MetaInfo}";
    LblSize.Text = $"Size: {resource.RawBytes.Length:N0} bytes";

    ScanButton.Visible = resource is AssemblyResource;
  }

  public void EnterPool()
  {
    Visible = false;
  }

  public void ExitPool() { }
}
