using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Lab4.Strategy;

public interface ISortStrategy
{
    List<int> Sort(List<int> items);
}

public class Ascending : ISortStrategy
{
    public List<int> Sort(List<int> items)
    {
        List<int> result = new List<int>(items);
        result.Sort();

        return result;
    }
}

public class Descending : ISortStrategy
{
    public List<int> Sort(List<int> items)
    {
        List<int> result = new List<int>(items);
        result.Sort();
        result.Reverse();

        return result;
    }
}
