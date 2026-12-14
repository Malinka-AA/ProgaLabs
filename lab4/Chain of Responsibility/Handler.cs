using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.ChainOfResponsibility;

public class Handler
{
    private readonly string _kind;
    private readonly string _name;
    private readonly Handler? _next;

    public Handler(string kind, string name, Handler? next = null)
    {
        _kind = kind;
        _name = name;
        _next = next;
    }

    public string Handle(string request)
    {
        if (request == _kind)
        {
            return _name;
        }

        if (_next != null)
        {
            return _next.Handle(request);
        }

        return "Не найдено";
    }
}
