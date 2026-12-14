using Lab4.Strategy;
using Lab4.ChainOfResponsibility;
using Lab4.Iterator;

namespace Lab4;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Strategy");

        List<int> data = new List<int> { 3, 1, 2 };
        Sorter sorter = new Sorter(new Ascending());

        Console.WriteLine(string.Join(", ", sorter.Sort(data)));

        sorter.Strategy = new Descending();

        Console.WriteLine(string.Join(", ", sorter.Sort(data)));
        Console.WriteLine(string.Join(", ", data));


        Console.WriteLine("\nChain of Responsibility");

        Handler tech = new Handler("tech", "Техподдержка");
        Handler billing = new Handler("bill", "Бухгалтерия", tech);

        Console.WriteLine(billing.Handle("bill"));
        Console.WriteLine(billing.Handle("tech"));
        Console.WriteLine(billing.Handle("other"));


        Console.WriteLine("\nIterator");

        Playlist playlist = new Playlist(new List<string> { "A", "B" });

        using IEnumerator<string> first = playlist.GetEnumerator();
        using IEnumerator<string> second = playlist.GetEnumerator();

        if (first.MoveNext())
        {
            Console.WriteLine(first.Current);
        }

        if (first.MoveNext())
        {
            Console.WriteLine(first.Current);
        }

        if (second.MoveNext())
        {
            Console.WriteLine(second.Current);
        }

        Console.WriteLine(first.MoveNext());

        foreach (string track in playlist)
        {
            Console.WriteLine(track);
        }
    }
}
