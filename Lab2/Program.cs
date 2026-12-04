using System;
using Lab2.models;
namespace Lab2;
internal class Program
{
    static void Main(string[] args)
    {
        Archer arch1 = new Archer(1, "Archer1", 0, 0, 100, 20);
        Archer arch2 = new Archer(2, "Archer2", 0, 0, 150, 15);
        
        arch1.Move(5, 5);
        arch2.Attack(arch1);

        Console.WriteLine(arch1.GetHP);
        Console.WriteLine(arch1.X+" "+arch1.Y);
    }
}

