using System;
using System.Linq;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Model.Serialization;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Model.Services;
using MediaBrowser.Controller.Net;
namespace Orbit;
public sealed class Plugin : BasePlugin<MediaBrowser.Model.Plugins.BasePluginConfiguration>
{
    public Plugin(IApplicationPaths paths, IXmlSerializer xml) : base(paths,xml) {}
    public override string Name => "Orbit";
    public override Guid Id => new Guid("017af657-15ad-4e53-9b61-6adf0e8954a1");
}
[Route("/Orbit/Inventory","GET")]
[Authenticated]
public class Inventory {}
public class OrbitService(ILibraryManager library) : IService
{
    public object Get(Inventory request)
    {
        var rows = library.GetItemList(new InternalItemsQuery {Recursive=true});
        return new {Marker="Orbit-1", Items=rows.Where(x=>x is Movie).ToDictionary(x=>x.InternalId.ToString(),x=>x.Name)};
    }
}
