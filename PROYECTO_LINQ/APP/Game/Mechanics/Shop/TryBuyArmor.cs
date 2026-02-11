using System;
using ProyectoRPG.Models;
using ProyectoRPG.Game.Mechanics.Inventory;

namespace TryBuy
{
    public  class PurchaseArmor
    {
        public static void TryBuyArmor(Player player, Armor armor)
        {
            if (player.Coins >= armor.Cost)
            {
                player.Coins -= armor.Cost;
                player.EquippedArmor = armor;
                Console.WriteLine($"Has comprado y equipado {armor.Name}.");
            }
            else
            {
                Console.WriteLine("No tienes suficientes monedas.");
            }
        }
    }
}