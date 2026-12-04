using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.models;

public abstract class Unit : GameObject
{
    public bool IsAlive => GetHP > 0;
    public double GetHP { get; private set; }

    protected Unit(int id, string name, int x, int y, double hp) : base(id, name, x, y)
    {
        if (hp < 0)
        {
            throw new ArgumentException("HP cannot be negative.");
        }
        GetHP = hp;
    }

    public void ReceiveDamage(double damage)
    {
        if (damage < 0)
        {
            throw new ArgumentException("Damage cannot be negative.");
        }
        GetHP -= damage;
        if (GetHP <=0) 
            GetHP = 0;
    }
}
