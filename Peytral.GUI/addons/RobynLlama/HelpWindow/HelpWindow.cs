using System;
using System.Collections.Generic;
using Godot;

namespace RobynLlama.HelpWindow;

[GlobalClass, Tool]
public partial class HelpWindow : PanelContainer
{
  [Export, ExportGroup("Properties")]
  public string HelpWindowTitle = "Help Window Title";

  [Export]
  public HelpPageData[] PageData
  {
    get => _pageData;
    set
    {
      _pageData = value;
      if (Engine.IsEditorHint())
        UpdateConfigurationWarnings();
    }
  }

  [Export]
  public Texture2D FolderIcon = null;
  [Export]
  public Texture2D TopicIcon = null;

  [Export, ExportGroup("Internal")]
  public HelpItemsTree HelpTree;
  [Export]
  public Label LblHelpTitle;
  [Export]
  public Label LblContentTitle;
  [Export]
  public RichTextLabel RtfContent;

  private HelpPageData[] _pageData;

  private record struct PageBundle(HelpPageData Page, TreeItem Item);
  private readonly Dictionary<string, PageBundle> Pages = [];

  public override void _Ready()
  {
    var root = HelpTree.CreateItem();
    LblHelpTitle.Text = HelpWindowTitle;
    HelpTree.ItemActivated += LoadSelectedPage;
    RtfContent.MetaClicked += HandleLink;

    HelpTree.FolderIcon = FolderIcon;
    HelpTree.TopicIcon = TopicIcon;

    foreach (var item in PageData)
    {
      var treeItem = HelpTree.AddItemToTree(item.PageIdentifier, item.FriendlyName);
      Pages[item.PageIdentifier] = new(item, treeItem);
    }

  }

  private void HandleLink(Variant meta)
  {
    if (!Pages.TryGetValue(meta.AsString(), out var data))
      return;

    HelpTree.SetSelected(data.Item, 0);
    HelpTree.QueueRedraw();
  }

  private void LoadSelectedPage()
  {
    if (HelpTree.GetNextSelected(null) is not TreeItem selected)
      return;

    if (selected.GetChildCount() > 0)
    {
      selected.Collapsed = !selected.Collapsed;
      return;
    }

    LoadPageByID(selected.GetMetadata(0).AsString());
  }

  private void LoadPageByID(string id)
  {
    if (!Pages.TryGetValue(id, out var data))
      return;

    LblContentTitle.Text = data.Page.PageTitle;
    RtfContent.Text = data.Page.PageContent;
  }

  public override string[] _GetConfigurationWarnings()
  {
    if (_pageData.Length == 0)
    {
      return ["Help window with no configured pages will have no content"];
    }

    HashSet<string> identifiers = [];
    List<string> warnings = [];

    foreach (var item in _pageData)
    {
      if (item is null)
        continue;

      if (!identifiers.Add(item.PageIdentifier))
        warnings.Add($"Duplicate page identifier: {item.PageIdentifier}");
    }

    return [.. warnings];
  }
}
