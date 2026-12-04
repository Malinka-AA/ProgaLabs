using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab2.Interfaces;

namespace Lab2.models;

public class MobileHouse : Building, IMovable
{
    public MobileHouse(int id, string name, int x, int y, bool built) : base(id, name, x, y, built)
    {
    }

    public void Move(int newX, int newY)
    {
        if (!IsBuilt)
            throw new InvalidOperationException("This house is not built yet.");
        X = newX;
        Y = newY;
    }
}
