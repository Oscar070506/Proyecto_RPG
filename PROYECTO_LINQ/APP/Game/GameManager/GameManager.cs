using System;
using System.IO;
using System.Text.Json;
using ProyectoRPG.Models;
using ProyectoRPG.Game.Mechanics.Combat;
using ProyectoRPG.Game.Mechanics.ShopSystem;

namespace ProyectoRPG.GameManager
{
    public static class LevelLoader
    {
        public static LevelData ReadJson(string relativePath)
        {
            string basePath = AppContext.BaseDirectory;
            string fullPath = Path.Combine(basePath, relativePath);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"No se encontró el archivo JSON en: {fullPath}");

            string json = File.ReadAllText(fullPath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<LevelData>(json, options);
        }
    }
    
    public class GameManager
    {
        public Player Player { get; private set; }
        public LevelData CurrentLevel { get; private set; }

        public int CurrentLevelNumber { get; private set; }

        public void StartGame()
        {
            Player = new Player();

            LoadLevel(1);
            RunLevel();

            LoadLevel(2);
            RunLevel();

            LoadLevel(3);
            RunLevel();
        }

        public void LoadLevel(int level)
        {
            CurrentLevelNumber = level;
            string path = $"Game/BaseDeDatos/lvl0{level}/lvl0{level}.json";

            CurrentLevel = LevelLoader.ReadJson(path);
        }

        public void RunLevel()
        {
            // Anuncio especial para el nivel final
            if (CurrentLevelNumber == 3)
            {
                Console.WriteLine("=== NIVEL FINAL ===\n");
            }
            else
            {
                Console.WriteLine("Comenzando el nivel...\n");
            }

            // SALAS DE COMBATE 
            foreach (var room in CurrentLevel.Rooms)
            {
                Console.WriteLine($"Entrando en la sala {room.Id} ({room.Type})");
                CombatSystem.RunCombat(Player, room, CurrentLevel);
                Console.WriteLine();
            }

            // TIENDA 
            Console.WriteLine("======= TIENDA ======");
            ShopSystem.HandleShop(Player, CurrentLevel.Shop);
            Console.WriteLine();

            // BOSS 
            Console.WriteLine("=== SALA DEL BOSS ===");

            bool bossVictory = BossCombatSystem.StartBossCombat(Player, CurrentLevel.BossRoom);

            if (!bossVictory)
            {
                Console.WriteLine("\nGAME OVER");
                Environment.Exit(0);
            }

            // Si es el último nivel, finalizamos el juego
            if (CurrentLevelNumber == 3)
            {
                Console.WriteLine("\nENHORABUENA - HAS ACABADO");
                return;
            }

            // Si no es el último nivel, pasamos al siguiente
            Console.WriteLine("\n-----------------------------");
            Console.WriteLine("SIGUIENTE NIVEL...\n");
        }

        public static void WaitForKeyPress()
        {
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ReadKey(true);
        }
    }
}
