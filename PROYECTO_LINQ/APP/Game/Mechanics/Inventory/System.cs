using System;
using ProyectoRPG.Models;

namespace ProyectoRPG.Game.Mechanics.Inventory
{
    public static class InventorySystem
    {
        public static void AddLootToInventory(Player player, string loot)
        {
            switch (loot)
            {
                case "Monedas":
                    player.Coins += 15;
                    break;
                case "Bombas":
                    player.Bombs += 1;
                    break;
                case "Llaves":
                    player.Keys += 1;
                    break;
            }
        }

        public static void ShowItems(Player player)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔══════════════════════════╗");
            Console.WriteLine("║      🧳 INVENTARIO       ║");
            Console.WriteLine("╚══════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"💰 Monedas: {player.Coins}");
            Console.WriteLine($"💣 Bombas: {player.Bombs}");
            Console.WriteLine($"🗝️ Llaves: {player.Keys}");
            Console.ResetColor();

            Console.WriteLine();

            if (player.EquippedWeapon != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"🗡️ Arma equipada: {player.EquippedWeapon.Name}  |  Daño: +{player.EquippedWeapon.Damage}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("🗡️ Arma equipada: Ninguna");
            }
            Console.ResetColor();

            if (player.EquippedArmor != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"🛡️ Armadura equipada: {player.EquippedArmor.Name}  |  Defensa: +{player.EquippedArmor.HealthBonus}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("🛡️ Armadura equipada: Ninguna");
            }
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╚══════════════════════════╝\n");
            Console.ResetColor();
        }
    }
}
