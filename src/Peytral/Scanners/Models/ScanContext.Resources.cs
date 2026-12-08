using System;
using System.Collections.Generic;
using System.Linq;
using Peytral.Scanners.Models.Resources;

namespace Peytral.Scanners.Models;

public partial class ScanContext
{
  private readonly Lazy<ResourceDescriptor[]> _resources;
  public ResourceDescriptor[] Resources => _resources.Value;
  public void CollectContextsFromResources(ICollection<ScanContext> ctxs)
  {
    foreach (var item in Resources)
    {
      if (item is AssemblyResource asm && asm.CreateContextForAssembly() is ScanContext ctx)
      {
        ctxs.Add(ctx);
        ctx.CollectContextsFromResources(ctxs);
      }
    }
  }
  private ResourceDescriptor[] FindAllResources()
  {
    List<ResourceDescriptor> resources = [];
    foreach (var item in Assembly.Modules.SelectMany(x => x.Resources))
    {
      var res = ResourceDescriptor.FromMonoResource(item);
      res.LocationInfo = Assembly.Name.Name;
      resources.Add(res);
      if (res is ResourceContainer cont)
        cont.CollectSubResources(resources);
    }

    return [.. resources];
  }
}
