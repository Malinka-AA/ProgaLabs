using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab2.Interfaces;

namespace Lab2.models;

public class Archer : Unit, IAttacker, IMovable
{
    public double DamageQuantity { get; }
    public Archer (int id, string name, int x, int y, double health, double damageQuantity): base(id, name, x, y, health)
    {
        if (damageQuantity <= 0)
            throw new ArgumentException("Damage quantity cant be fewer than zero");
        DamageQuantity = damageQuantity;
    }

    public void Attack(Unit target)
    {
        if (!IsAlive) 
            throw new InvalidOperationException("Your unit is already dead.");

        if (target.IsAlive)
            target.ReceiveDamage(DamageQuantity);
        else
            throw new InvalidOperationException("Cannot attack a dead unit.");
    }

    public void Move(int newX, int newY)
    {
        if (!IsAlive)
            throw new InvalidOperationException("Your unit is already dead.");

        X = newX;
        Y = newY;
    }
}
