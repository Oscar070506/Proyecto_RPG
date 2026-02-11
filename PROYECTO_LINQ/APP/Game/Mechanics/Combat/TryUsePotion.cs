using System;
using ProyectoRPG.Game.Mechanics.Combat;
using ProyectoRPG.Models;

namespace TryUse
{
    public static class TryUsePotion
    {
        public static bool UsePotion(Player player)
        {
            // Si no hay pociones en el inventario, no hacemos nada
            if (!player.Inventory.ContainsKey("Poción de Vida") &&
                !player.Inventory.ContainsKey("Poción de Vida +") &&
                !player.Inventory.ContainsKey("Poción de Vida ++"))
                return false;

            Console.WriteLine("\nTienes pociones en tu inventario.");
            Console.Write("¿Quieres usar una para curarte? (s/n): ");

            string input = Console.ReadLine()?.ToLower();
            if (input != "s")
                return false;

            Console.WriteLine("\n¿Qué poción quieres usar?");
            Console.WriteLine("1) Poción de Vida (+20 HP)");
            Console.WriteLine("2) Poción de Vida + (+50 HP)");
            Console.WriteLine("3) Poción de Vida ++ (+75 HP)");
            Console.WriteLine("0) Cancelar");

            string choice = Console.ReadLine();

            string potionName;
            int healAmount;

            switch (choice)
            {
                case "1":
                    potionName = "Poción de Vida";
                    healAmount = 20;
                    break;

                case "2":
                    potionName = "Poción de Vida +";
                    healAmount = 50;
                    break;

                case "3":
                    potionName = "Poción de Vida ++";
                    healAmount = 75;
                    break;

                default:
                    Console.WriteLine("No usas ninguna poción.");
                    return false;
            }

            // Comprobar si realmente la tiene
            if (!player.Inventory.ContainsKey(potionName) || player.Inventory[potionName] <= 0)
            {
                Console.WriteLine($"No tienes {potionName}.");
                return false;
            }

            // Curar sin superar la vida máxima
            int maxHP = PlayerCombat.GetTotalHP(player);
            int hpBefore = player.HP;

            player.HP = Math.Min(player.HP + healAmount, maxHP);
            player.Inventory[potionName]--;

            Console.WriteLine($"\nUsas {potionName} y recuperas {player.HP - hpBefore} HP.");
            Console.WriteLine($"HP actual: {player.HP}/{maxHP}");

            return true;
        }
    }
}
