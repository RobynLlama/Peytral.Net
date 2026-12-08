using System.IO;
using Godot;
using Peytral.Observations;
using Peytral.Scanners.Models.Resources;

[GlobalClass]
public partial class ResourceListBox : VBoxContainer
{
  [Export]
  public PackedScene ResourcePrefab;
  [Export]
  public int InitialPoolSize = 50;

  private ResourceDescriptor CurrentResource;
  private ItemPool<ResourceViewPrefab> Pool;

  public override void _Ready()
  {
    Pool = new(CreatePoolItem);
    Pool.SetMinCapacity(InitialPoolSize);
  }

  private void FileSelected(string path) =>
    File.WriteAllBytes(path, CurrentResource.RawBytes);

  private void RequestSaveResource(ResourceDescriptor resource)
  {
    CurrentResource = resource;
    DialogManager.RequestSaveFile(
      FileSelected,
      [],
      Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), resource.Name));
  }

  private ResourceViewPrefab CreatePoolItem()
  {
    var child = ResourcePrefab.Instantiate<ResourceViewPrefab>();
    child.Visible = false;
    child.SaveResourceCallback = RequestSaveResource;
    AddChild(child);

    return child;
  }

  public void DisplayResource(ResourceDescriptor des)
  {
    var child = Pool.Checkout();
    //Move this child to the bottom of the list because its the newest
    MoveChild(child, -1);
    child.DisplayResource(des);
    child.Visible = true;
  }

  public void ClearList() =>
    Pool.ReturnAllToPool();
}
