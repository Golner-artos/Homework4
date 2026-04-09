using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary1
{
    public class Player
    {
        public string Name { get; set; }
        public List<Item> Inventory { get; set; }
        public Player(string name)
        {
            Name = name;
            Inventory = new List<Item>();
        }
        public void AddItem(Item item)
        {
            Inventory.Add(item);
        }
        public void RemoveItem(string itemName)
        {
            Inventory.RemoveAll(i => i.Name == itemName);
        }
        public double getTotalWeight()
        {
            return Inventory.Sum(i => i.Weight);
        }
        public double getTotalPrice()
        {
            return Inventory.Sum(i => i.Price);
        }
        public void FindLevel(int level) 
        {
            foreach(var item in Inventory.Where(i => i.Level == level))
            {
                Console.WriteLine(item);
            }
        }
        public void FindByPrice(double price)
        {
            foreach (var item in Inventory.Where(i => i.Price == price))
            {
                Console.WriteLine(item);
            }
        }
    }
}   