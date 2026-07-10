// ReSharper disable CollectionNeverUpdated.Global

using SystemTools.SystemToolsShared;

namespace CrawlerDomain.DbModels;

public sealed class HostModel : ItemData
{
    public int HostId { get; set; }
    public required string HostName { get; set; }
    public bool HostProhibited { get; set; }

    public ICollection<UrlModel> Urls { get; set; } = new HashSet<UrlModel>();
    public ICollection<HostByBatch> HostsByBatches { get; set; } = new HashSet<HostByBatch>();
    public ICollection<Robot> Robots { get; set; } = new HashSet<Robot>();
}
