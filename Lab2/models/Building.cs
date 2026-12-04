using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.models;
public abstract class Building : GameObject
{
    public bool IsBiult { get; private set; }
    protected Building(int id, string name, int x, int y,bool built) : base(id, name, x, y)
    {
        IsBiult = built;
    }

    public void Build()
    {
        IsBiult = true;
    }
}
