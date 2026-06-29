public class Player
{
    public string Name;
    public int Health;
    public int Mana;
    public int Attack;
    public int Defense;
    public int Gold;
    public int XP;
    public int Level;
    public int HealthPotions;
    public Player(string name, int health, int mana, int attack, int defense, int gold, int xp, int level, int healthPotions)
    {
        Name = name;
        Health = health;
        Mana = mana;
        Attack = attack;
        Defense = defense;
        Gold = gold;
        XP = xp;
        Level = level;
        HealthPotions = healthPotions;
    }

}