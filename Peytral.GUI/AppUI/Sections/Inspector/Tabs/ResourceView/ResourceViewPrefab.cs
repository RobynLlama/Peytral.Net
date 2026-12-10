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
  [Export, ExportGroup("Text")]
  public Label LblName;
  [Export]
  public Label LblLocation;
  [Export]
  public Label LblSize;

  private ResourceDescriptor CurrentResource;

  public Action<ResourceDescriptor> SaveResourceCallback;

  public override void _Ready()
  {
    SaveButton.Pressed += () => SaveResourceCallback?.Invoke(CurrentResource);
  }

  public void DisplayResource(ResourceDescriptor resource)
  {
    CurrentResource = resource;
    LblName.Text = $"Name: {resource.Name}";
    LblLocation.Text = $"Location: {resource.LocationInfo}";
    LblSize.Text = $"Size: {resource.RawBytes.Length:N0} bytes";
  }

  public void EnterPool()
  {
    Visible = false;
  }

  public void ExitPool() { }
}
