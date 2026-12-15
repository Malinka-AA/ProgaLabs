using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Adapter;

public interface ISender
{
    void Send(string text);
}

public class PublisherAdapter : ISender
{
    private readonly ExternalPublisher _sdk;

    public PublisherAdapter(ExternalPublisher sdk)
    {
        _sdk = sdk;
    }

    public void Send(string text)
    {
        Dictionary<string, string> body = new Dictionary<string, string>
        {
            { "message", text }
        };

        _sdk.Publish(body);
    }
}
