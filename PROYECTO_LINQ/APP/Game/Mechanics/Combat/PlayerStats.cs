using ProyectoRPG.Models;

namespace ProyectoRPG.Game.Mechanics.Combat
{
    public static class PlayerCombat
    {
        public static int GetTotalHP(Player player)
        {
            return player.HP + (player.EquippedArmor?.HealthBonus ?? 0);
        }

        public static int Attack(Player player)
        {
            return player.EquippedWeapon?.Damage ?? 20; // Daño base
        }

        public static void ReceiveDamage(Player player, int dmg)
        {
            player.HP -= dmg;
        }
    }
}
