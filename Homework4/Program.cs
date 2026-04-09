using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClassLibrary1;

namespace Homework4
{
 internal class Program
    {
        static void Main(string[] args)
        {
           TaskInventory();
        }
        static void TaskInventory()
        {
            Player player = new Player("John");

            player.AddItem(new Item("Sword", 5, 100.0, 1));
            player.AddItem(new Item("Armor", 7, 150.0, 1));
            player.AddItem(new Item("Potion", 2, 50.0, 0.5));

            Console.WriteLine("Player Inventory:");
            foreach (var item in player.Inventory)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine($"Total Weight: {player.getTotalWeight()}");
            Console.WriteLine($"Total Price: {player.getTotalPrice()}");
            Console.WriteLine("Items with Level 5:");
            player.FindLevel(5);

            Console.WriteLine("After remove: ");
            foreach (var item in player.Inventory)
            {
                Console.WriteLine(item);
            }
        }
    }
}
