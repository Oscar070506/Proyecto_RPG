using System;
using ProyectoRPG.Models;
using ProyectoRPG.Game.Mechanics.Inventory;

namespace TryBuy
{
    public  class PurchasePotion
    {
        public static void TryBuyPotion(Player player, Potion potion)
        {
            if (player.Coins >= potion.Cost)
            {
                player.Coins -= potion.Cost;
                Console.WriteLine($"Has comprado {potion.Name}.");

                InventorySystem.AddLootToInventory(player, potion.Name);
                InventorySystem.ShowItems(player);

            } else
            {
                Console.WriteLine("No tienes suficientes monedas.");
            }
        }
    }
}