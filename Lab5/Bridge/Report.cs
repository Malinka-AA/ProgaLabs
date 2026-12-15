using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab5.Bridge;

public class Report
{
    public string Title { get; }
    public int Submitted { get; }

    public Report(string title, int submitted)
    {
        Title = title;
        Submitted = submitted;
    }
}
