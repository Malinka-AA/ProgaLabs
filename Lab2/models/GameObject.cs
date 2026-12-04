using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.models;

public abstract class GameObject
{
    public int Id { get; }
    public string Name { get; }
    public int X { get; protected set; }
    public int Y { get; protected set;}
    protected GameObject(int id, string name, int x, int y)
    {
        Id = id;
        Name = name;
        X = x;
        Y = y;
    }
}
