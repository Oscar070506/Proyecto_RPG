using System;
using ProyectoRPG.Models;
using ProyectoRPG.Game.Mechanics.Inventory;

namespace TryBuy
{
    public  class PurchaseWeapon
    {
        public static void TryBuyWeapon(Player player, Weapon weapon)
        {
            if (player.Coins >= weapon.Cost)
            {
                player.Coins -= weapon.Cost;
                player.EquippedWeapon = weapon;
                Console.WriteLine($"Has comprado y equipado {weapon.Name}.");
            }
            else
            {
                Console.WriteLine("No tienes suficientes monedas.");
            }
        }
    }
}