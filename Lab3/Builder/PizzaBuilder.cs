using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3.Builder;

public class PizzaBuilder
{
    private readonly string _dough;
    private readonly string _sauce;
    private readonly List<string> _toppings = new List<string>();

    public PizzaBuilder(string dough, string sauce)
    {
        _dough = dough;
        _sauce = sauce;
    }

    public PizzaBuilder Add(string topping)
    {
        _toppings.Add(topping);
        return this;
    }

    public Pizza Build()
    {
        return new Pizza(_dough, _sauce, _toppings);
    }
}
