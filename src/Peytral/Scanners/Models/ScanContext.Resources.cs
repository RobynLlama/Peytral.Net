using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Peytral.Scanners.Models.Resources;

namespace Peytral.Scanners.Models;

public partial class ScanContext
{
  private readonly Lazy<ResourceDescriptor[]> _resources;
  public ResourceDescriptor[] Resources => _resources.Value;
  public ICollection<ScanContext> CollectContextsFromResources(CancellationToken token = default)
  {
    List<ScanContext> ctxs = [];

    foreach (var item in Resources)
    {
      token.ThrowIfCancellationRequested();

      if (item is AssemblyResource asm && asm.CreateContextForAssembly() is ScanContext ctx)
      {
        ctxs.Add(ctx);
        ctxs.AddRange(ctx.CollectContextsFromResources(token));
      }
    }

    return ctxs;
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
