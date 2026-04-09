using System;
namespace ClassLibrary1
{
    public class Item
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public double Price { get; set; }
        public double Weight { get; set; }

        public Item(string name, int level, double price, double weight)
        {
            Name = name;
            Level = level;
            Price = price;
            Weight = weight;
        }
        public override string ToString()
        {
            return $"Name: {Name}, Level: {Level}, Price: {Price}, Weight: {Weight}";
        }
    }
}
