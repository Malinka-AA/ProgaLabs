using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Adapter;

public class ExternalPublisher
{
    public List<Dictionary<string, string>> Payloads { get; } = new List<Dictionary<string, string>>();

    public void Publish(Dictionary<string, string> body)
    {
        Payloads.Add(body);
    }
}
