using System;
using System.Linq;
using ProyectoRPG.Game.Mechanics.Inventory;
using ProyectoRPG.Models;
using TryBuy;

namespace ProyectoRPG.Game.Mechanics.ShopSystem
{
    public static class ShopSystem
    {
        private static Random rng = new Random();

        public static void HandleShop(Player player, Shop shop)
        {
            if (shop == null)
            {
                Console.WriteLine("DEBUG: ShopSystem ha recibido -> shop = null");
                return;
            }

            Console.WriteLine("Has entrado en la tienda.");
            Console.WriteLine($"Tienes {player.Coins} monedas.");
            Console.WriteLine("¿Quieres comprar algo? (s/n)");

            string input = Console.ReadLine()?.ToLower();

            if (input != "s")
            {
                Console.WriteLine("Sales de la tienda.");
                return;
            }

           DisplayShopItems(player, shop);

            if(player.Coins > 0)
            {
                Console.WriteLine($"\nTe quedan {player.Coins} monedas.");
                Console.WriteLine("¿Quieres volver a la tienda? (s/n)");

                string keepPurchasing = Console.ReadLine()?.ToLower();

                if (keepPurchasing == "s")
                {
                    DisplayShopItems(player, shop);
                }
                else
                {
                    Console.WriteLine("Sales de la tienda.");
                }
            }
            else
            {
                Console.WriteLine("\nNo te quedan monedas. Sal de la tienda.");
            }
        
        }


        public static void DisplayShopItems(Player player, Shop shop)
        {

            // Selección aleatoria de artículos
            var weapon = shop.Weapons.OrderBy(w => rng.Next()).First();
            var armor = shop.Armors.OrderBy(a => rng.Next()).First();
            var potion = shop.Potions.OrderBy(p => rng.Next()).First();

            Console.WriteLine("\n╔═════════════════════ TIENDA ═════════════════════════╗");
            Console.WriteLine($"║ 1. ⚔ {weapon.Name} | Daño: {weapon.Damage} | Coste: {weapon.Cost}💰");
            Console.WriteLine($"║ 2. 🛡 {armor.Name} | +{armor.HealthBonus} HP | Coste: {armor.Cost}💰");
            Console.WriteLine($"║ 3. 🧪  {potion.Name} | Cura: {potion.HealthRecovered} | Coste: {potion.Cost}💰");
            Console.WriteLine("║ 0. 🚪 Salir");
            Console.WriteLine("╚══════════════════════════════════════════════════ ═════╝");
            Console.Write("\nElige una opción: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    PurchaseWeapon.TryBuyWeapon(player, weapon);
                    break;

                case "2":
                    PurchaseArmor.TryBuyArmor(player, armor);
                    break;

                case "3":
                    PurchasePotion.TryBuyPotion(player, potion);
                    break;

                default:
                    Console.WriteLine("No compras nada.");
                    break;
            }
        }
    }
}
