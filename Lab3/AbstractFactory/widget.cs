using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3.AbstractFactory;

public interface IButton
{
    string Paint();
}

public interface ICheckbox
{
    string Paint();
}

public class WindowsButton : IButton
{
    public string Paint()
    {
        return "Windows button";
    }
}

public class WindowsCheckbox : ICheckbox
{
    public string Paint()
    {
        return "Windows checkbox";
    }
}

public class MacButton : IButton
{
    public string Paint()
    {
        return "macOS button";
    }
}

public class MacCheckbox : ICheckbox
{
    public string Paint()
    {
        return "macOS checkbox";
    }
}
