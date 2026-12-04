using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab2.Interfaces;

namespace Lab2.models;

public class Fort : Building, IAttacker
{
    public double DamageQuantity { get; private set; }

    public Fort(int id, string name, int x, int y, bool built, double damagequantity) : base(id, name, x, y, built)
    {
        if (damagequantity <= 0)
            throw new ArgumentException("Damage quantity cant be fewer than zero");
        DamageQuantity = damagequantity;
    }

    public void Attack(Unit target)
    {
        if (!IsBuilt)
            throw new InvalidOperationException("This fort is not built yet.");

        if (!target.IsAlive)
            throw new InvalidOperationException("Target unit is already dead.");
        
        target.ReceiveDamage(DamageQuantity);
    }
}
