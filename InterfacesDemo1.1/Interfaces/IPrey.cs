namespace InterfacesDemo.Interfaces
{
    interface IPrey : IAnimal
    {
        int FleeSpeed { get; set; }
        void Flee();
    }
}
