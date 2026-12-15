using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Bridge;

public abstract class ReportView
{
    private readonly IOutput _output;

    protected ReportView(IOutput output)
    {
        _output = output;
    }

    protected abstract string Format(Report report);

    public void Show(Report report)
    {
        string text = Format(report);
        _output.Write(text);
    }
}
