using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3.Builder;

public class Pizza
{
    public string Dough { get; }
    public string Sauce { get; }
    public IReadOnlyList<string> Toppings { get; }

    public Pizza(string dough, string sauce, List<string> toppings)
    {
        Dough = dough;
        Sauce = sauce;
        Toppings = new List<string>(toppings).AsReadOnly();
    }

    public void Show()
    {
        Console.WriteLine($"Dough: {Dough}");
        Console.WriteLine($"Sauce: {Sauce}");
        Console.WriteLine($"Toppings: {string.Join(", ",Toppings)}");
    }
}
