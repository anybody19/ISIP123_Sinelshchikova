using System;
enum Enemy {Goblin, Skelet, Mag}
enum Box { Potion, Weapon, Armor}
class Player
{
    public int HP;
    public int MaxHP = 100;
    public Player()
        {
        HP = MaxHP;
        }
    public void Info()
    {
        Console.WriteLine($"Player HP: {HP}/{MaxHP}");

    }
}
class Program
{
    static Random rnd = new Random();
    static void Main()
    {
        Player player = new Player();
        int turn = 1;


    }




}