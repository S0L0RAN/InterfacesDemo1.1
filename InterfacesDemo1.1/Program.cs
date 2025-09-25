using System;
using InterfacesDemo.Interfaces;
using InterfacesDemo.Models;

namespace InterfacesDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Minimal Interfaces Demo ===\n");

            Cat cat = new Cat { Name = "Cat", AttackSpeed = 10 };
            Fish fish = new Fish { Name = "Fish", FleeSpeed = 8 };

            cat.Purr();
            cat.Attack(fish);

            fish.Flee();
            fish.Attack(fish);
        }
    }
}
