using System;
using InterfacesDemo.Interfaces;

namespace InterfacesDemo.Models
{
    class Fish : IPrey, IPredator
    {
        public string Name { get; set; }
 
        public int FleeSpeed { get; set; }
        public int AttackSpeed { get; set; }
 
        public void Flee()
        {
            Console.WriteLine("Fish is fleeing!");
        }
 
        public void Attack(IPrey prey)
        {
            Console.WriteLine("Fish attacked another fish!");
        }
    }
}
