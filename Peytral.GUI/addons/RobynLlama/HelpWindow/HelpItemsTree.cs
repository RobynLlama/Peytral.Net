using System;
using System.Collections.Generic;
using Godot;

namespace RobynLlama.HelpWindow;

[GlobalClass, Tool]
public partial class HelpItemsTree : Tree
{
  [Export]
  public string PathSep { get; private set; } = "/";

  public Texture2D FolderIcon = null;
  public Texture2D TopicIcon = null;

  private readonly Dictionary<string, TreeItem> ItemCacheByPath = [];

  public override void _Ready()
  {
    Clear();
    if (string.IsNullOrEmpty(PathSep))
      PathSep = "/";
  }

  public void SwitchToItemByPath(string path)
  {
    if (!ItemCacheByPath.TryGetValue(path, out var item))
    {
      foreach (var thing in ItemCacheByPath.Keys)
        GD.Print(thing);
      return;
    }

    //walk and unfold item
    var parent = item.GetParent();
    while (parent is not null)
    {
      parent.Collapsed = false;
      parent = parent.GetParent();
    }

    item.Select(0);
    ScrollToItem(item);
    EmitSignal(Tree.SignalName.ItemActivated);
  }

  /// <summary>
  /// Adds an item to the display tree by a fully qualified path
  /// </summary>
  /// <param name="path">The fully qualified path to add</param>
  /// <param name="displayName">Optional parameter if the item's display name should be different from its path</param>
  /// <remarks>
  /// The fully qualified path is used as the key to look up which
  /// item was selected. Furthermore this method cannot tolerate a
  /// previously added file item being treated as a directory
  /// E.G. <br />AddItemToTree("MyItems/Item1"); AddItemToTree("MyItems/Item1/Item2");
  /// </remarks>
  public TreeItem AddItemToTree(string path, string displayName = null)
  {
    var parts = path.Split(PathSep, StringSplitOptions.RemoveEmptyEntries);
    var currentPath = string.Empty;
    TreeItem currentParent = null;

    //Inside this loop will only be directories
    //the final item is omitted to the end
    for (int i = 0; i < parts.Length - 1; i++)
    {
      var itemName = parts[i];
      currentPath = string.IsNullOrEmpty(currentPath)
        ? itemName
        : $"{currentPath}{PathSep}{itemName}";

      if (!ItemCacheByPath.TryGetValue(currentPath, out TreeItem cachedDir))
      {
        cachedDir = CreateItem(currentParent);
        cachedDir.SetText(0, itemName);
        cachedDir.SetIcon(0, FolderIcon);
        cachedDir.Collapsed = true;
        //don't set any meta here, let child count determine
        //what action is taken (might not be great test this)

        ItemCacheByPath[currentPath] = cachedDir;
      }

      currentParent = cachedDir;
    }

    //this is the actual final item/file
    displayName ??= parts[^1];
    var item = CreateItem(currentParent);
    item.SetText(0, displayName);
    item.SetIcon(0, TopicIcon);
    //the full path to load text from
    item.SetMetadata(0, path);

    ItemCacheByPath[path] = item;

    return item;
  }
}
