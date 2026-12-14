using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4.Strategy;

public class Sorter
{
    public ISortStrategy Strategy { get; set; }

    public Sorter(ISortStrategy strategy)
    {
        Strategy = strategy;
    }

    public List<int> Sort(List<int> items)
    {
        return Strategy.Sort(items);
    }
}
