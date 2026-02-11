using System.Collections.Generic;

namespace ProyectoRPG.Models
{

    public class Player
    {
        public int HP { get; set; } = 100;
        public int Coins { get; set; } = 0;
        public int Bombs { get; set; } = 0;
        public int Keys { get; set; } = 0;

        public Weapon EquippedWeapon { get; set; }
        public Armor EquippedArmor { get; set; }

        // Se crea un nuevo diccionario para el inventario, que usara el sistema de loot y el de tienda.
        public Dictionary<string, int> Inventory { get; set; } = new Dictionary<string, int>();
    }

    public enum RoomType
    {
        Combat,
        Shop,
        BossRoom
    }

    public class Room
    {
        public int Id { get; set; }
        public RoomType Type { get; set; }
        public List<string> Enemies { get; set; }
        public string Loot { get; set; }
    }

    public class BossRoom
    {
        public string Boss { get; set; } 
        public int Level { get; set; }
        public int HP { get; set; } 
        public string SpecialAttack { get; set; }
    }

    public class Enemy
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int HP { get; set; }
    }

    public class Boss
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int HP { get; set; }
        public string SpecialAttack { get; set; }
    }

    public class Weapon
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public int Cost { get; set; }
    }

    public class Armor
    {
        public string Name { get; set; }
        public int HealthBonus { get; set; }
        public int Cost { get; set; }
    }

    public class Potion
    {
        public string Name { get; set; }
        public int HealthRecovered { get; set; }
        public int Cost { get; set; }
    }
    public class Shop
    {
        public List<Weapon> Weapons { get; set; }
        public List<Armor> Armors { get; set; }
        public List<Potion> Potions {get; set; }
    }

    public class LevelData
    {
        public List<Room> Rooms { get; set; }
        public BossRoom BossRoom { get; set; }
        public List<Enemy> Enemies { get; set; }
        public List<Boss> Bosses { get; set; }
        public List<string> Loot { get; set; }
        public Shop Shop { get; set; }
    }
}
