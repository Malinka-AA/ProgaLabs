using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3.FactoryMethod;

public abstract class LoggerCreator
{
    protected abstract ILogger CreateLogger();

    public void LogMessage(string message)
    {
        ILogger logger = CreateLogger();
        logger.Log(message);
    }
}

public class ConsoleCreator : LoggerCreator
{
    protected override ILogger CreateLogger()
    {
        return new ConsoleLogger();
    }
}

public class FileCreator : LoggerCreator
{
    protected override ILogger CreateLogger()
    {
        return new FileLogger("app.log");
    }
}
