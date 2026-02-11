using System;
using System.Threading;
using ProyectoRPG.Models;

namespace ProyectoRPG.Game.Mechanics.Combat
{
    public static class BossCombatSystem
    {
        private static Random rng = new Random();

        public static bool StartBossCombat(Player player, BossRoom bossRoom)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n╔══════════════════════════════════════╗");
            Console.WriteLine("║        👑  COMBATE FINAL  👑          ║");
            Console.WriteLine("║        ⚔️  CONTRA EL JEFE  ⚔️          ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nTe enfrentas a:");
            Console.WriteLine($"🔥 {bossRoom.Boss} 🔥");
            Console.WriteLine($"❤️  HP del Jefe: {bossRoom.HP}");
            Console.WriteLine($"💢 Ataque especial: {bossRoom.SpecialAttack}\n");
            Console.ResetColor();

            // HP inicial del jugador
            player.HP = PlayerCombat.GetTotalHP(player);

            int bossHP = bossRoom.HP;

            // Mientras Ambos sigan vivos.
            while (player.HP > 0 && bossHP > 0)
            {
                // TURNO DEL JUGADOR
                Thread.Sleep(700);

                int dmg = PlayerCombat.Attack(player);
                bossHP -= dmg;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n🗡️  Atacas al jefe → {dmg} daño");
                Console.WriteLine($"   HP del Jefe: {Math.Max(bossHP, 0)}");
                Console.ResetColor();

                if (bossHP <= 0)
                    break;

                // TURNO DEL JEFE
                Thread.Sleep(700);

                // El jefe tiene un 25% de probabilidad de usar su ataque especial.
                bool useSpecial = rng.Next(0, 100) < 25;

                int bossDamage;

                if (useSpecial)
                {
                    bossDamage = bossRoom.Level * 12;

                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine($"\n⚡ {bossRoom.Boss} usa su ATAQUE ESPECIAL:");
                    Console.WriteLine($"🔥 {bossRoom.SpecialAttack} 🔥");
                    Console.ResetColor();
                }
                else
                {
                    bossDamage = bossRoom.Level * 5;
                }

                PlayerCombat.ReceiveDamage(player, bossDamage);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"{bossRoom.Boss} te golpea → {bossDamage} daño");
                Console.WriteLine($"❤️  Tu HP: {Math.Max(player.HP, 0)}");
                Console.ResetColor();

                if (player.HP <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkRed;
                    Console.WriteLine("\n☠️  Has sido derrotado por el jefe final...");
                    Console.WriteLine("╔══════════════╗");
                    Console.WriteLine("║   GAME OVER   ║");
                    Console.WriteLine("╚══════════════╝");
                    Console.ResetColor();
                    return false;
                }
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n✨ ¡HAS DERROTADO AL JEFE FINAL! ✨");
            Console.WriteLine("🏆 ¡Eres el héroe de esta aventura! 🏆");
            Console.ResetColor();
            GameManager.GameManager.WaitForKeyPress();


            return true;
        }
    }
}
