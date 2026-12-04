using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab2.models;

namespace Lab2.Interfaces;

public interface IAttacker
{
    void Attack(Unit target);
}
