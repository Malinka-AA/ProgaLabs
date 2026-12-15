using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Proxy;

public interface IReportStore
{
    string Read(string reportId);
}

public class ReportStore : IReportStore
{
    private readonly Dictionary<string, string> _reports =
        new Dictionary<string, string>{{ "R1", "Лабораторные" }};

    public int Reads { get; private set; }

    public string Read(string reportId)
    {
        Reads++;
        return _reports[reportId];
    }
}
