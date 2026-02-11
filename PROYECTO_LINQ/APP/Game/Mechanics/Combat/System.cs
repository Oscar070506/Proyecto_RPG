using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using ProyectoRPG.Game.Mechanics.Inventory;
using ProyectoRPG.Models;
using TryUse;

namespace ProyectoRPG.Game.Mechanics.Combat
{
    public static class CombatSystem
    {
        private static Random rng = new Random();

        public static void RunCombat(Player player, Room room, LevelData level)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║        ⚔️  SALA DE COMBATE ⚔️          ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.ResetColor();

            Console.WriteLine("\nEnemigos en esta sala:");
            foreach (var enemyName in room.Enemies)
                Console.WriteLine($" • {enemyName}");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n>>> ¡Comienza el combate! <<<");
            Console.ResetColor();

            // Ejecutamos el combate real
            bool victory = StartCombat(player, room, level);

            // Si StartCombat devuelve false, el jugador ha muerto
            if (!victory)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n💀 Has caído en combate...");
                Console.WriteLine("╔══════════════╗");
                Console.WriteLine("║   GAME OVER   ║");
                Console.WriteLine("╚══════════════╝");
                Console.ResetColor();
                Environment.Exit(0);
            }

            // Si llega aquí, ha ganado
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n🎉 ¡Has ganado la sala {room.Id}! 🎉");
            Console.ResetColor();

            // Gestión del loot
            if (!string.IsNullOrEmpty(room.Loot))
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"\n🎁 Has obtenido: {room.Loot}");
                Console.ResetColor();

                InventorySystem.AddLootToInventory(player, room.Loot);
                InventorySystem.ShowItems(player);
            }

            TryUsePotion.UsePotion(player);
        }

        public static bool StartCombat(Player player, Room room, LevelData level)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔════════════════════════╗");
            Console.WriteLine("║   ⚔️ COMBATE INICIADO ⚔️   ║");
            Console.WriteLine("╚════════════════════════╝");
            Console.ResetColor();

            List<Enemy> enemies = BuildEnemyList(room, level);

            // En vez de crear una variable local para la vida del jugador,
            // cojo constantemente el valor total del Model.cs y lo voy actualizando.
            player.HP = PlayerCombat.GetTotalHP(player);

            // Mientras la vida del jugador y de los enemigos sea mayor a 0:
            TryUseBomb.UseBomb(player, enemies);
            
            while (player.HP > 0 && enemies.Any(e => e.HP > 0))
            {
                // --- TURNO DEL JUGADOR ---
                Thread.Sleep(700);
                Enemy target = enemies.First(e => e.HP > 0);

                int dmg = PlayerCombat.Attack(player);
                target.HP -= dmg;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n🗡️  Atacas a {target.Name} → {dmg} daño");
                Console.WriteLine($"   HP enemigo restante: {Math.Max(target.HP, 0)}");
                Console.ResetColor();

                if (target.HP <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"✨ {target.Name} ha sido derrotado.");
                    Console.ResetColor();
                }

                // En caso de derrotar a los enemigos, se acaba el bucle y, por tanto, el combate.
                if (!enemies.Any(e => e.HP > 0))
                    break;

                // --- TURNO DEL ENEMIGO ---
                Thread.Sleep(400);
                Enemy attacker = enemies
                                .Where(e => e.HP > 0)
                                .OrderBy(e => rng.Next())
                                .First();

                int enemyDamage = attacker.Level * 5;
                PlayerCombat.ReceiveDamage(player, enemyDamage);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n💥 {attacker.Name} te golpea → {enemyDamage} daño");
                Console.WriteLine($"   ❤️ Tu HP restante: {Math.Max(player.HP, 0)}");
                Console.ResetColor();

                if (player.HP <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n☠️  Has sido derrotado...");
                    Console.ResetColor();
                    return false;
                }
            }

            GameManager.GameManager.WaitForKeyPress();
            return true;
        }

        // Se crea una lista de enemigos a partir de los nombres en la sala y los datos del nivel
        // cargados desde el JSON
        private static List<Enemy> BuildEnemyList(Room room, LevelData level)
        {
            var list = new List<Enemy>();

            foreach (var enemyName in room.Enemies)
            {
                var data = level.Enemies
                                .FirstOrDefault(e => e.Name == enemyName);

                if (data == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"⚠️ ERROR: Enemigo '{enemyName}' no existe en el JSON.");
                    Console.ResetColor();
                    continue;
                }

                list.Add(new Enemy
                {
                    Name = data.Name,
                    Level = data.Level,
                    HP = data.HP
                });
            }

            return list;
        }

    }
}
