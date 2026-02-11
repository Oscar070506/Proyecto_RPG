using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoRPG.Models;

namespace TryUse
{
    public static class TryUseBomb
    {
        public static bool UseBomb(Player player, List<Enemy> enemies)
        {
            // Si no tiene bombas, no hacemos nada
            if (!player.Inventory.ContainsKey("Bomba") || player.Inventory["Bomba"] <= 0)
                return false;

            Console.WriteLine($"\nTienes {player.Inventory["Bomba"]} bomba(s). ¿Quieres usar una para infligir 30 de daño a todos los enemigos? (s/n)");
            string input = Console.ReadLine()?.ToLower();

            if (input != "s")
                return false;

            // Usa la bomba
            player.Inventory["Bomba"] -= 1;
            Console.WriteLine("\n¡Lanzas una bomba! Explota causando 30 de daño a todos los enemigos.");

            foreach (var enemy in enemies)
            {
                enemy.HP -= 30;
                Console.WriteLine($" - {enemy.Name} recibe 30 de daño. (HP restante: {Math.Max(enemy.HP, 0)})");

                if (enemy.HP <= 0)
                    Console.WriteLine($"   {enemy.Name} ha sido derrotado por la explosión.");
            }

            // Si todos murieron por la bomba → combate ganado automáticamente
            return !enemies.Any(e => e.HP > 0);
        }
  
    }
}