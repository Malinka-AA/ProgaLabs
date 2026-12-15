using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Bridge;

public interface IOutput
{
    void Write(string text);
}

public class ConsoleOutput : IOutput
{
    public void Write(string text)
    {
        Console.WriteLine(text);
    }
}

public class BufferOutput : IOutput
{
    public List<string> Messages { get; } = new List<string>();

    public void Write(string text)
    {
        Messages.Add(text);
    }
}
