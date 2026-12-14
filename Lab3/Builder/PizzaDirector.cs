using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3.Builder;

public static class PizzaDirector
{
    public static Pizza MakeHawaiian(PizzaBuilder builder)
    {
        return builder.Add("ham").Add("pineapple").Build();
    }
}
