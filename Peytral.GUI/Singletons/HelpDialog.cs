using System;
using Godot;
using RobynLlama.HelpWindow;

public partial class HelpDialog : Window
{
  [Export]
  public HelpWindow InnerWindow;

  public static HelpDialog Instance { get; private set; }

  public override void _Ready()
  {
    InnerWindow.HelpTree.SwitchToItemByPath("home");
    Instance = this;
    CloseRequested += () => Visible = false;
  }

  public void ShowPage(string path)
  {
    InnerWindow.HelpTree.SwitchToItemByPath(path);

    if (!Visible)
      PopupCentered();
  }
}
