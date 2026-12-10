using System;
using Godot;

namespace RobynLlama.HelpWindow;

[GlobalClass, Tool]
public partial class HelpPageData : Resource
{
  [Export]
  public string PageIdentifier;
  [Export]
  public string FriendlyName;
  [Export]
  public string PageTitle;
  [Export(PropertyHint.MultilineText)]
  public string PageContent;
}
