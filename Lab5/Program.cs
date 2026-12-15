using Lab5.Proxy;
using Lab5.Adapter;
using Lab5.Bridge;

namespace Lab5;

internal class Program
{
    static void Notify(ISender sender, string text)
    {
        sender.Send(text);
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Proxy");

        ReportStore store = new ReportStore();
        IReportStore cached = new CachedReportStore(store);

        Console.WriteLine(cached.Read("R1"));
        Console.WriteLine(cached.Read("R1"));
        Console.WriteLine(store.Reads);


        Console.WriteLine("\nAdapter");

        ExternalPublisher sdk = new ExternalPublisher();
        ISender sender = new PublisherAdapter(sdk);

        Notify(sender, "Отчёт готов");
        Console.WriteLine(sdk.Payloads[0]["message"]);
    }
}