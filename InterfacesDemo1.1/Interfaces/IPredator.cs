namespace InterfacesDemo.Interfaces
{
    interface IPredator : IAnimal
    {
        int AttackSpeed { get; set; }
        void Attack(IPrey prey);
    }
}
