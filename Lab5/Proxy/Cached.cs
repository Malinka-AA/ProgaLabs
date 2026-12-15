using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Proxy;

public class CachedReportStore : IReportStore
{
    private readonly IReportStore _source;

    private readonly Dictionary<string, string> _cache =
        new Dictionary<string, string>();

    public CachedReportStore(IReportStore source)
    {
        _source = source;
    }

    public string Read(string reportId)
    {
        if (!_cache.ContainsKey(reportId))
        {
            string report = _source.Read(reportId);
            _cache[reportId] = report;
        }

        return _cache[reportId];
    }
}
